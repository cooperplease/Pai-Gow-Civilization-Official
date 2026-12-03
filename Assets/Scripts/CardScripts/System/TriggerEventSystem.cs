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

    public override String ToString()
    {
        return trigger.ToString();
    }
    public async Task Resolve()
    {
        await trigger.Activate(gameEvent);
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

    public async Task ResolveNextTrigger()
    {
        StackObject trigger =  stack.Pop();
        await trigger.Resolve();
    }
    
}
public class TriggerEventSystem
{
    Dictionary<String, List<Trigger>> triggers;
    private Dictionary<String, List<Action>> dialogueTriggers;
    private Func<Task> StateBasedActions;
    private List<StackObject> pendingStackObjects = new List<StackObject>();
    public bool PendingObjects => pendingStackObjects.Count > 0;
    
    public TriggerEventSystem(Func<Task> stateBasedActions)
    {
        StateBasedActions = stateBasedActions;
        triggers = new Dictionary<string, List<Trigger>>();
        dialogueTriggers = new Dictionary<string, List<Action>>();
    }

    public void AddTrigger(String eventName, Trigger trigger)
    {
        if (!triggers.ContainsKey(eventName))
        {
            triggers.Add(eventName, new List<Trigger>());
        }
        triggers[eventName].Add(trigger);
    }
    
    public void AddDialogueTrigger(String eventName, Action dialogueTrigger)
    {
        if (!dialogueTriggers.ContainsKey(eventName))
        {
            dialogueTriggers.Add(eventName, new List<Action>());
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
            Debug.Log(eventName+ " triggered");
            foreach (Action action in new List<Action>(dialogueList))
            {
                if(action!=null) action.Invoke();
            }
        }

        //await StateBasedActions();
    }

    public void AddPendingStackObject(StackObject stackObject)
    {
        pendingStackObjects.Add(stackObject);
    }

    public void AddTriggersToStack(Stack stack)
    {
        pendingStackObjects.Reverse();
        foreach (StackObject stackObject in pendingStackObjects)
        {
            stack.AddTrigger(stackObject);
        }
        pendingStackObjects.Clear();
    }
}

public class GameEvent
{
    public string Name { get; }
    public Card card { get; }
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

    public async Task Activate(GameEvent gameEvent = null)
    {
        if (card != null)
        {
            await data.ability.Activate(new EffectContext(card, roundManager, gameEvent));
        }
        else
        {
            await data.ability.Activate(new EffectContext(roundManager, gameEvent));
        }
    }
}
