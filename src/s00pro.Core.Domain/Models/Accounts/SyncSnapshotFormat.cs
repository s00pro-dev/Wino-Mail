namespace s00pro.Core.Domain.Models.Accounts;

/// <summary>Stub for deleted SyncSnapshotFormat enum - static class with const byte fields.</summary>
public static class SyncSnapshotFormat
{
    public const byte KeySourcePassphrase = 0;
    public const byte KeySourceAccountPassword = 1;
    public const int MagicLength = 4;
    public static readonly byte[] Magic = [0x53, 0x53, 0x4E, 0x50]; // "SSNP"
    public const int SaltLength = 16;
    public const int NonceLength = 12;
    public const int HeaderLength = MagicLength + SaltLength + NonceLength + 1 + 1 + 4 + 4 + 4 + 4 + 4 + 1;
    public const int TagLength = 16;
    public const int FormatVersionOffset = 0;
    public const byte CurrentFormatVersion = 1;
    public const int KeySourceOffset = 1;
    public const byte KdfIdOffset = 2;
    public const byte KdfArgon2id = 0;
    public const int MemoryKiBOffset = 3;
    public const int IterationsOffset = 7;
    public const int ParallelismOffset = 11;
    public const int FlagsOffset = 15;
    public const byte FlagGzip = 1;
    public const int SaltOffset = 16;
    public const int NonceOffset = 32;
    public const int MinPayloadLength = HeaderLength + TagLength;
}
