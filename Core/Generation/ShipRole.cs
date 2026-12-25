namespace WriteOff.Core.Generation;

/// <summary>What a ship was built to do. The role sets the list of modules along its spine.</summary>
public enum ShipRole
{
    /// <summary>A cargo ship.</summary>
    Hauler,

    /// <summary>Carries fluid in tanks.</summary>
    Tanker,

    /// <summary>Carries passengers in rows of cabins.</summary>
    Liner,

    /// <summary>Works the ring's rock with a rig.</summary>
    MiningTug,

    /// <summary>Keeps order, with an armoury.</summary>
    Patrol,

    /// <summary>A private pleasure ship, with a salon.</summary>
    Yacht,

    /// <summary>Carries settlers and their freight.</summary>
    ColonyTransport,

    /// <summary>Maps the ring, with a laboratory.</summary>
    SurveyShip,
}
