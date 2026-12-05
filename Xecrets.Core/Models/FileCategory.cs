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

namespace Xecrets.Core.Models;

/// <summary>
/// The kind of content a file is classified as by <see cref="Public.FileTypeClassifier"/>.
/// </summary>
public enum FileCategory
{
    /// <summary>
    /// No category, such as for data that is not kept in memory. Data is never classified as this.
    /// </summary>
    None = 0,

    /// <summary>
    /// Anything that is not classified as one of the other categories.
    /// </summary>
    Other,

    /// <summary>
    /// Text in any encoding that can be detected from its byte order mark, by ANSI heuristics or UTF-8.
    /// </summary>
    Text,

    /// <summary>
    /// An image in one of the recognized image formats.
    /// </summary>
    Image,

    /// <summary>
    /// A PDF document.
    /// </summary>
    Pdf,
}
