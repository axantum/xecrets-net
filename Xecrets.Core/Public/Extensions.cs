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

using Microsoft.Extensions.DependencyInjection;

using Xecrets.Core.Implementation;
using Xecrets.Core.Models;

namespace Xecrets.Core.Public;

public static class Extensions
{
    /// <summary>
    /// Returns the public key in PEM format.
    /// </summary>
    public static string ToPem(this PublicKey publicKey) =>
        publicKey.ToUserPublicKey().PublicKey.ToString()!;

    public static IServiceCollection AddXecretsCore(this IServiceCollection services)
    {
        Runtime.Register();
        services.AddSingleton<ICoreServices, CoreServices>();
        return services;
    }

    /// <summary>
    /// Decode text, leaving out a byte order mark at the start that is the preamble of the encoding, which <see
    /// cref="Encoding.GetString(ReadOnlySpan{byte})"/> decodes as U+FEFF.
    /// </summary>
    /// <param name="encoding">The encoding of the text.</param>
    /// <param name="text">The text, as it was written.</param>
    /// <returns>The decoded text.</returns>
    public static string DecodeText(this Encoding encoding, ReadOnlySpan<byte> text)
    {
        ReadOnlySpan<byte> preamble = encoding.Preamble;

        return encoding.GetString(text.StartsWith(preamble) ? text[preamble.Length..] : text);
    }
}
