
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DocxTemplater.Test.Compatibility
{
#if NETCOREAPP3_1
    public static class StreamExtension
    {
        public static int ReadExactly(this Stream stream, byte[] buffer, int offset, int count)
        {
            int minimumBytes = count;
            Debug.Assert(minimumBytes <= buffer.Length - offset);
            int totalRead = 0;
            while (totalRead < minimumBytes)
            {
                int read = stream.Read(buffer, offset + totalRead, count - totalRead);
                if (read == 0)
                {
                    if (true)
                    {
                        throw new EndOfStreamException("Unable to read beyond the end of the stream.");
                    }
                }
                totalRead += read;
            }
            return totalRead;
        }

        public static int ReadExactly(this Stream stream, Span<byte> buffer)
        {
            int minimumBytes = buffer.Length;
            Debug.Assert(minimumBytes <= buffer.Length);

            int totalRead = 0;
            while (totalRead < minimumBytes)
            {
                int read = stream.Read(buffer.Slice(totalRead));
                if (read == 0)
                {
                    if (true)
                    {
                        throw new EndOfStreamException("Unable to read beyond the end of the stream.");
                    }
                }

                totalRead += read;
            }

            return totalRead;
        }
    }
#endif
}
