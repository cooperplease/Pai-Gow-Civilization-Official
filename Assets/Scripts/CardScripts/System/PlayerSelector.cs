using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerSelector
{
    abstract public List<CardPlayer> Resolve(EffectContext source);
}

public class Opponent : PlayerSelector
{
    public override List<CardPlayer> Resolve(EffectContext source)
    {
        return new List<CardPlayer>() {source.controller.opponent};
    }
}

public class Owner : PlayerSelector
{
    public override List<CardPlayer> Resolve(EffectContext source)
    {
        return new List<CardPlayer>(){source.controller};
    }
}

public class ActivePlayer : PlayerSelector
{
    public override List<CardPlayer> Resolve(EffectContext source)
    {
        return new List<CardPlayer> { source.roundManager.activePlayer };
    }
}
public class InctivePlayer : PlayerSelector
{
    public override List<CardPlayer> Resolve(EffectContext source)
    {
        return new List<CardPlayer> { source.roundManager.activePlayer.opponent };
    }
}

public class PreselectedPlayer : PlayerSelector
{
    public CardPlayer player;
    public PreselectedPlayer(CardPlayer player)
    {
        this.player = player;
    }
    public override List<CardPlayer> Resolve(EffectContext source)
    {
        if(player!=null) return new List<CardPlayer>(){player};
        else return new List<CardPlayer>();
    }

    public List<CardPlayer> Resolve()
    {
        if(player!=null) return new List<CardPlayer>(){player};
        else return new List<CardPlayer>();
    }
}