namespace Synchronizer.ROs;

public class ArchiveAroundRo
{
    public ArchivePacketRo? Before { get; init; }
    public ArchivePacketRo? After { get; init; }
    public double? UsualIntervalMs { get; init; }
}
