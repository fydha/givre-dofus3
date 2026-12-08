// Coquilles inertes pour GivreCore.Mitm et GivreCore.Injection (absents du depot publie).
// Elles existent uniquement pour que le moteur compile : aucune connexion, aucun proxy,
// aucune injection. Toute tentative de demarrage leve TransportDisabledException.
namespace GivreCore.Mitm
{
    public sealed class TransportDisabledException()
        : InvalidOperationException("Transport desactive dans ce fork : ni proxy MITM ni connexion au jeu.");

    public enum Direction { ClientToServer, ServerToClient }

    public sealed partial class TcpProxyServer
    {
        public TcpProxyServer(int port) { Port = port; }
        public int Port { get; }
        public Guid ProxyInstanceId { get; } = Guid.NewGuid();

        // Jamais demarre : aucun lien de transport n'est jamais "courant".
        public bool HasEverStarted => false;
        public bool RequiresTransportProvenance => true;

#pragma warning disable CS0067 // evenements jamais declenches : il n'y a pas de transport
        public event Action<string>? Log;
        public event Action<int>? ConnectionClosed;
        public event Action<TransportLinkProvenance>? TransportLinkClosed;
        public event Action<CapturedMessage>? MessageCaptured;
        public event Action<TransportFrameObservation>? TransportFrameObserved;
#pragma warning restore CS0067

        public void Start() => throw new TransportDisabledException();
        public void Stop() { }
        public bool Replay(int connectionId, Direction direction, byte[] bytes) => throw new TransportDisabledException();
        public bool Replay(TransportLinkProvenance link, Direction direction, byte[] bytes) => throw new TransportDisabledException();
        public bool IsCurrentTransportLink(TransportLinkProvenance provenance) => false;
        public bool IsCurrentCapturedLink(CapturedMessage captured) => false;
    }
}

namespace GivreCore.Injection
{
    public static class DllInjector
    {
        public static bool Inject(int pid, string dllPath) => throw new GivreCore.Mitm.TransportDisabledException();
    }
}

namespace GivreCore.Mitm
{
    public sealed record CapturedMessage(long Seq, Direction Direction, int ConnectionId, uint ProcessId,
        string Code, IReadOnlyList<GivreCore.Protobuf.ProtoField> Payload, byte[] RawFrame)
    {
        public TransportLinkProvenance? Provenance { get; init; }
    }

    public readonly record struct TransportLinkProvenance(Guid ProxyInstanceId, int ConnectionId, uint ProcessId,
        long LinkToken, long RunEpoch);

    public sealed record TransportFrameObservation(TransportLinkProvenance Provenance, Direction Direction, byte[] Frame);
}
