
namespace EmployeeBackend.Utils;

public static class IdGenerator
{
    public static string GenerateId(string prefix, int length)
    {
        if (length < 1) length = 1;

        const string alphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

        // Generate NanoID dengan panjang 'length'
        string nanoId = NanoidDotNet.Nanoid.Generate(size: length, alphabet: alphabet);

        return prefix + nanoId;
    }
}
