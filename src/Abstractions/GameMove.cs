using BoardGames.Abstractions.Games;
using MessagePack;

namespace BoardGames.Abstractions;

[MessagePackObject(true)]
[UnionTag(typeof(MnkGameMove), 0)]
[UnionTag(typeof(RpsMove), 1)]
[UnionTag(typeof(ConnectFourMove), 2)]
[UnionTag(typeof(ReversiMove), 3)]
public abstract partial record GameMove
{
    public int PlayerIndex { get; init; }
    public Moment Time { get; init; }
}
