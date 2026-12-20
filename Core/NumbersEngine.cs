using System.Buffers;
using System.Buffers.Text;
using System.Text;

namespace Numbers_Core;

public enum Method { Ascending = 1, Descending = 2 }

public static class NumbersEngine
{
    public const int MaxNumber = 100_000_000; // Changing this value may affect the performance of the program!
    public const int DisplayLimit = 10_000;

    public static (string Text, bool Truncated) BuildPreview(int n, Method method)
    {
        int shown = Math.Min(n, DisplayLimit);
        StringBuilder sb = new(shown * 6);
        for (int k = 0; k < shown; k++)
        {
            if (k > 0) sb.Append(' ');
            sb.Append(method == Method.Ascending ? k + 1 : n - k);
        }
        return (sb.ToString(), n > shown);
    }

    public static long ExpectedFileSize(int n)
    {
        if (n <= 0) return 0;
        long total = 0, start = 1;
        int digits = 1;
        while (start <= n)
        {
            long end = Math.Min(n, start * 10 - 1);
            total += (end - start + 1) * digits;
            start *= 10;
            digits++;
        }
        return total + (n - 1);
    }

    public static async Task WriteFileAsync(string path, int n, Method method, CancellationToken ct = default)
    {
        try { await WriteCoreAsync(path, n, method, ct); }
        catch
        {
            try { File.Delete(path); } catch { } // No half-written file left behind.
            throw;
        }
    }

    private static async Task WriteCoreAsync(string path, int n, Method method, CancellationToken ct)
    {
        const int margin = 32;
        FileStreamOptions options = new()
        {
            Mode = FileMode.Create, Access = FileAccess.Write, Share = FileShare.None,
            BufferSize = 4096, Options = FileOptions.Asynchronous
        };
        await using FileStream fs = new(path, options);
        byte[] buf = ArrayPool<byte>.Shared.Rent(1 << 20);
        try
        {
            int pos = 0;
            for (int k = 0; k < n; k++)
            {
                if (pos >= buf.Length - margin)
                {
                    await fs.WriteAsync(buf.AsMemory(0, pos), ct);
                    pos = 0;
                }
                if (k > 0) buf[pos++] = (byte)' ';
                Utf8Formatter.TryFormat(method == Method.Ascending ? k + 1 : n - k, buf.AsSpan(pos), out int written);
                pos += written;
            }
            if (pos > 0) await fs.WriteAsync(buf.AsMemory(0, pos), ct);
            await fs.FlushAsync(ct);
        }
        finally { ArrayPool<byte>.Shared.Return(buf); }
    }
}
