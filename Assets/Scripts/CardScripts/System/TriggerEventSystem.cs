using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class StackObject
{
    public Trigger trigger;
    public GameEvent gameEvent;
    public StackObject(Trigger trigger,  GameEvent gameEvent)
    {
        this.trigger = trigger;
        this.gameEvent = gameEvent;
    }

    public async Task<bool> PutOnStack()
    {
        return await trigger.PutOnStack(gameEvent);
    }

    public override String ToString()
    {
        return trigger.ToString();
    }
    public void Resolve()
    {
        trigger.Activate(gameEvent);
    }
}
public class Stack
{
    private Stack<StackObject> stack = new Stack<StackObject>();
    public bool IsEmpty => stack.Count == 0;
    public int Count => stack.Count;
    public StackObject abilityToResolve => stack.Peek();

    public void AddTrigger(StackObject stackObject)
    {
        stack.Push(stackObject);
    }

    public void ResolveNextTrigger()
    {
        StackObject trigger =  stack.Pop();
        trigger.Resolve();
    }
    
}
public class TriggerEventSystem
{
    Dictionary<String, List<Trigger>> triggers;
    private Dictionary<String, List<Action<GameEvent>>> dialogueTriggers;
    private Func<Task> StateBasedActions;
    private List<StackObject> pendingStackObjects = new List<StackObject>();
    public bool PendingObjects => pendingStackObjects.Count > 0;
    
    public TriggerEventSystem(Func<Task> stateBasedActions)
    {
        StateBasedActions = stateBasedActions;
        triggers = new Dictionary<string, List<Trigger>>();
        dialogueTriggers = new Dictionary<string, List<Action<GameEvent>>>();
    }

    public void AddTrigger(String eventName, Trigger trigger)
    {
        if (!triggers.ContainsKey(eventName))
        {
            triggers.Add(eventName, new List<Trigger>());
        }
        triggers[eventName].Add(trigger);
    }
    
    public void AddDialogueTrigger(String eventName, Action<GameEvent> dialogueTrigger)
    {
        if (!dialogueTriggers.ContainsKey(eventName))
        {
            dialogueTriggers.Add(eventName, new List<Action<GameEvent>>());
        }
        dialogueTriggers[eventName].Add(dialogueTrigger);
    }

    public void RemoveTrigger(String eventName, Trigger trigger)
    {
        if (triggers.ContainsKey(eventName))
        {
            triggers[eventName].Remove(trigger);
        }
    }
    
    public void TriggerEvent(GameEvent gameEvent)
    {
        String eventName = gameEvent.Name;
        if (triggers.TryGetValue(eventName, out var list))
        {
            Debug.Log(eventName+ " triggered");
            foreach (Trigger trigger in new List<Trigger>(list))
            {
                if(trigger!=null) pendingStackObjects.Add(new  StackObject(trigger, gameEvent));
            }
        }
        else
        {
            Debug.Log(eventName+ " triggered with 0 listeners");
        }
        
        if (dialogueTriggers.TryGetValue(eventName, out var dialogueList))
        {
            Debug.Log(eventName+ " triggered for dialogue");
            foreach (Action<GameEvent> action in new List<Action<GameEvent>>(dialogueList))
            {
                if(action!=null) action.Invoke(gameEvent);
            }
        }

        //await StateBasedActions();
    }

    public void AddPendingStackObject(StackObject stackObject)
    {
        pendingStackObjects.Add(stackObject);
    }

    public async Task AddTriggersToStack(Stack stack)
    {
        while (pendingStackObjects.Count > 0)
        {
            List<StackObject> batch = new List<StackObject>(pendingStackObjects);
            pendingStackObjects.Clear();

            foreach (StackObject stackObject in batch)
            {
                try
                {
                    if (await stackObject.PutOnStack()) stack.AddTrigger(stackObject);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }
    }
}

public class GameEvent
{
    public string Name { get; }
    public Card card { get; }
    public Card dealingDamage { get; }
    public Card takingDamage { get; }
    public CardPlayer player { get; }
    public int amount { get; }
    public CardZone from { get; }
    public CardZone to { get; }

    public GameEvent(string name, Card card = null, CardPlayer player = null, int amount = 0, CardZone from = null, CardZone to = null)
    {
        Name = name;
        this.card = card;
        this.player = player;
        this.amount = amount;
        this.from = from;
        this.to = to;
    }
    
    public GameEvent(string name, CardPlayer player, int amount = 0)
    {
        Name = name;
        this.player = player;
        this.amount = amount;
    }

    public GameEvent(string name, Card dealingDamage, Card takingDamage, int amount = 0)
    {
        Name = name;
        this.dealingDamage = dealingDamage;
        this.takingDamage = takingDamage;
        this.amount = amount;
    }
}

public sealed class EffectContext
{
    public Card cardSource { get; }
    public GameEvent gameEvent { get; }
    public RoundManager roundManager { get; }
 
    public EffectContext(Card source, RoundManager roundManager, GameEvent gameEvent = null, CardPlayer controller = null)
    {
        this.cardSource = source;
        this.roundManager = roundManager;
        this.gameEvent = gameEvent;
    }

    public EffectContext(RoundManager roundManager, GameEvent gameEvent = null)
    {
        this.roundManager = roundManager;
        this.gameEvent = gameEvent;
    }
    
    public CardPlayer controller => cardSource?.state.owner ?? roundManager?.activePlayer;
    public Card eventCard => gameEvent?.card;
    public CardPlayer eventPlayer => gameEvent?.player;
    
}

public class TriggerData
{
    public readonly string eventName;
    public readonly Ability ability;
    public TriggerData(string eventName, Ability ability)
    {
        this.eventName = eventName;
        this.ability = ability;
    }
}

public class Trigger
{
    private TriggerData data;
    private Card card;
    private RoundManager roundManager;

    public Trigger(TriggerData triggerData, RoundManager roundManager, Card card = null)
    {
        this.data = triggerData;
        this.card = card;
        this.roundManager = roundManager;
    }

    public override string ToString()
    {
        return data.ability.ToString();
    }

    public void AddTrigger(TriggerEventSystem triggerEventSystem)
    {
        triggerEventSystem.AddTrigger(data.eventName, this);
    }

    public void RemoveTrigger(TriggerEventSystem triggerEventSystem)
    {
        triggerEventSystem.RemoveTrigger(data.eventName, this);
    }

    public async Task<bool> PutOnStack(GameEvent gameEvent = null)
    {
        if (card != null)
        {
            return await data.ability.PutOnStack(new EffectContext(card, roundManager, gameEvent));
        }
        else
        {
            return await data.ability.PutOnStack(new EffectContext(roundManager, gameEvent));
        }
    }

    public void Activate(GameEvent gameEvent = null)
    {
        if (card != null)
        { 
            data.ability.Activate(new EffectContext(card, roundManager, gameEvent));
        }
        else
        {
            data.ability.Activate(new EffectContext(roundManager, gameEvent));
        }
    }
}
