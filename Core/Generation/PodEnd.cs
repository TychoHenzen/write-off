namespace WriteOff.Core.Generation;

/// <summary>One end of a pod's clamp: the pod's ring there and the ring of its host beside it.</summary>
internal readonly record struct PodEnd(PodClamp Clamp, RingFrame Pod, RingFrame Host)
{
    public string Id => $"{this.Clamp.Pod.Id}-clamp{this.Pod.Number}";
}
