namespace WriteOff.Core.Generation;

/// <summary>Picks which maker built the ship of a seed.</summary>
internal static class MakerStyles
{
    private static readonly MakerStyle Halvorsen = new HalvorsenStyle();

    private static readonly MakerStyle Meridian = new MeridianStyle();

    // ASSUMPTION: an odd seed gives a Halvorsen hauler and an even seed a Meridian one, because nothing yet says
    // how a seed picks its maker.
    public static MakerStyle Of(int seed) => int.IsOddInteger(seed) ? Halvorsen : Meridian;
}
