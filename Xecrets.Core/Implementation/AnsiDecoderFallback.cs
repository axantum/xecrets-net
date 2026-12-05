#region Coypright and GPL License

/*
 * Xecrets.Net - Copyright © 2022-2026, Svante Seleborg, All Rights Reserved.
 *
 * This code file is part of Xecrets.Net, parts of which in turn are derived from AxCrypt as licensed under GPL v3 or later.
 *
 * However, this code is not derived from AxCrypt and is separately copyrighted and only licensed as follows unless
 * explicitly licensed otherwise. If you use any part of this code in your software, please see https://www.gnu.org/licenses/
 * for details of what this means for you.
 *
 * Xecrets.Net is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version.
 *
 * Xecrets.Net is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License along with Xecrets.Net.  If not, see <https://www.gnu.org/licenses/>.
 *
 * The source repository can be found at https://github.com/axantum/xecrets-net please go there for more information,
 * suggestions and contributions. You may also visit https://www.axantum.com for more information about the author.
 */

#endregion Coypright and GPL License

using System.Text;

namespace Xecrets.Core.Implementation;

/// <summary>
/// A fallback for UTF-8 decoding that decodes bytes that are not valid UTF-8 in a single-byte ANSI encoding, for text
/// that is UTF-8 with parts in the ANSI encoding, such as text that is edited or appended to by programs that use
/// different encodings.
/// </summary>
/// <param name="ansiEncoding">The single-byte ANSI encoding.</param>
internal sealed class AnsiDecoderFallback(Encoding ansiEncoding) : DecoderFallback
{
    /// <summary>
    /// The longest invalid UTF-8 sequence that is passed to a fallback is three bytes, the start of a four-byte sequence,
    /// and each byte is one character in a single-byte encoding.
    /// </summary>
    public override int MaxCharCount => 3;

    public override DecoderFallbackBuffer CreateFallbackBuffer() => new AnsiDecoderFallbackBuffer(ansiEncoding);

    private sealed class AnsiDecoderFallbackBuffer(Encoding ansiEncoding) : DecoderFallbackBuffer
    {
        private string _chars = string.Empty;

        private int _index;

        public override int Remaining => _chars.Length - _index;

        public override bool Fallback(byte[] bytesUnknown, int index)
        {
            _chars = ansiEncoding.GetString(bytesUnknown);
            _index = 0;
            return _chars.Length > 0;
        }

        // Returns U+0000 when there are no more characters, as the contract of DecoderFallbackBuffer requires.
        public override char GetNextChar() => _index < _chars.Length ? _chars[_index++] : '\0';

        public override bool MovePrevious()
        {
            if (_index == 0)
            {
                return false;
            }

            --_index;
            return true;
        }

        public override void Reset()
        {
            _chars = string.Empty;
            _index = 0;
        }
    }
}
