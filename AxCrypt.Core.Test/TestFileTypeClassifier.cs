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

using NUnit.Framework;

using Xecrets.Core.Models;
using Xecrets.Core.Public;

// ReSharper disable once CheckNamespace
namespace AxCrypt.Core.Test;

[TestFixture]
public class TestFileTypeClassifier
{
    private static readonly Encoding _windows1252 = CodePagesEncodingProvider.Instance.GetEncoding(1252)!;

    private static readonly Encoding _shiftJis = CodePagesEncodingProvider.Instance.GetEncoding(932)!;

    [TestCase("report.docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
    [TestCase("report.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [TestCase("report.pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation")]
    [TestCase("report.doc", "application/msword")]
    [TestCase("report.xls", "application/vnd.ms-excel")]
    [TestCase("report.ppt", "application/vnd.ms-powerpoint")]
    [TestCase("report.odt", "application/vnd.oasis.opendocument.text")]
    public void OfficeAndOpenDocumentExtensionsMapToTheirOwnContentType(string fileName, string expectedContentType)
    {
        Assert.That(FileTypeClassifier.ContentTypeFromExtension(fileName), Is.EqualTo(expectedContentType));
    }

    [TestCase("clip.mp4", "video/mp4")]
    [TestCase("clip.MOV", "video/quicktime")]
    [TestCase("clip.webm", "video/webm")]
    [TestCase("song.mp3", "audio/mpeg")]
    [TestCase("song.m4a", "audio/mp4")]
    [TestCase("song.flac", "audio/flac")]
    [TestCase("photo.heic", "image/heic")]
    [TestCase("photo.HEIF", "image/heif")]
    [TestCase("photo.avif", "image/avif")]
    [TestCase("photo.jfif", "image/jpeg")]
    public void MediaExtensionsMapToTheirOwnContentType(string fileName, string expectedContentType)
    {
        Assert.That(FileTypeClassifier.ContentTypeFromExtension(fileName), Is.EqualTo(expectedContentType));
    }

    [TestCase("utf-8")]
    [TestCase("utf-16")]
    [TestCase("utf-16BE")]
    [TestCase("utf-32")]
    [TestCase("utf-32BE")]
    public void TextWithByteOrderMarkLooksLikeText(string encodingName)
    {
        Encoding encoding = Encoding.GetEncoding(encodingName);
        byte[] bytes = [.. encoding.Preamble, .. encoding.GetBytes("Räksmörgås – 日本語")];

        Assert.That(IsText(bytes, _windows1252), Is.True);
    }

    [Test]
    public void Utf8WithoutByteOrderMarkLooksLikeText()
    {
        Assert.That(IsText(new UTF8Encoding(false).GetBytes("Räksmörgås\t\u001b\b\f\u0085"), _windows1252), Is.True);
    }

    [Test]
    public void EmptySampleLooksLikeText()
    {
        Assert.That(IsText([], _windows1252), Is.True);
    }

    [TestCase("utf-8")]
    [TestCase("utf-16")]
    [TestCase("utf-16BE")]
    public void NulWithoutByteOrderMarkIsNotText(string encodingName)
    {
        Assert.That(IsText(Encoding.GetEncoding(encodingName).GetBytes("Some\0text"), _windows1252), Is.False);
    }

    [Test]
    public void Windows1252WithoutByteOrderMarkLooksLikeText()
    {
        Assert.That(IsText(_windows1252.GetBytes("Äpfel, Öl – 5 €\r\n\tÜberprüfung\f\u001b\u007f"), _windows1252), Is.True);
    }

    [TestCase(1252, new byte[] { 0x41, 0xFF, 0x81, 0x42 })]
    [TestCase(1252, new byte[] { 0x41, 0xFF, 0x9D, 0x42 })]
    [TestCase(1250, new byte[] { 0x41, 0xFF, 0x83, 0x42 })]
    [TestCase(1251, new byte[] { 0x41, 0xFF, 0x98, 0x42 })]
    public void BytesThatTheAnsiEncodingDoesNotDefineAreNotText(int codePage, byte[] sample)
    {
        Assert.That(IsText(sample, CodePagesEncodingProvider.Instance.GetEncoding(codePage)!), Is.False);
    }

    [Test]
    public void ABytePairThatIsNotAnyCharacterInADoubleByteAnsiEncodingIsNotText()
    {
        Assert.That(IsText([0x41, 0x81, 0x20, 0x42], _shiftJis), Is.False);
    }

    [Test]
    public void InvalidTextWithByteOrderMarkDoesNotLookLikeText()
    {
        Assert.That(IsText([.. Encoding.UTF8.Preamble, 0xC4, 0x70], _windows1252), Is.False);
    }

    [Test]
    public void IncompleteCharacterAtTheEndIsNotAnError()
    {
        byte[] bytes = Encoding.UTF8.GetBytes("abc日");

        Assert.That(IsText(bytes[..^1], _windows1252), Is.True);
    }

    [Test]
    public void IncompleteDoubleByteCharacterAtTheEndIsNotAnError()
    {
        byte[] bytes = _shiftJis.GetBytes("テキスト");

        Assert.That(IsText(bytes[..^1], _shiftJis), Is.True);
    }

    [TestCase("utf-8")]
    [TestCase("utf-16")]
    [TestCase("utf-16BE")]
    [TestCase("utf-32")]
    [TestCase("utf-32BE")]
    public void DecodeTextUsesTheEncodingOfTheByteOrderMark(string encodingName)
    {
        Encoding encoding = Encoding.GetEncoding(encodingName);
        const string text = "Räksmörgås – 日本語";

        Assert.That(Decode([.. encoding.Preamble, .. encoding.GetBytes(text)], _windows1252), Is.EqualTo(text));
    }

    [Test]
    public void DecodeTextUsesUtf8WithoutByteOrderMark()
    {
        const string text = "Räksmörgås – 日本語";

        Assert.That(Decode(new UTF8Encoding(false).GetBytes(text), _windows1252), Is.EqualTo(text));
    }

    [TestCase(1252, "Äpfel, Öl – 5 €")]
    [TestCase(1250, "Łódź, Gdańsk – zażółć")]
    [TestCase(1251, "Привет, мир")]
    [TestCase(932, "日本語のテキスト")]
    public void TextThatIsNotUtf8WithoutByteOrderMarkIsInTheAnsiEncoding(int codePage, string text)
    {
        Encoding ansi = CodePagesEncodingProvider.Instance.GetEncoding(codePage)!;
        byte[] bytes = ansi.GetBytes(text);

        Assert.That(IsText(bytes, ansi), Is.True);
        Assert.That(Decode(bytes, ansi), Is.EqualTo(text));
    }

    [Test]
    public void Utf8WithBytesInASingleByteAnsiEncodingIsDecodedWithEachInItsOwnEncoding()
    {
        byte[] bytes = [.. "Räksmörgås, "u8, .. _windows1252.GetBytes("Äpfel – 5 €"), .. ", 日本語"u8];

        Assert.That(IsText(bytes, _windows1252), Is.True);
        Assert.That(Decode(bytes, _windows1252), Is.EqualTo("Räksmörgås, Äpfel – 5 €, 日本語"));
    }

    [Test]
    public void Utf8WithABytePairInASingleByteAnsiEncodingIsDecodedWithEachInItsOwnEncoding()
    {
        byte[] bytes = [.. "Räksmörgås "u8, .. _windows1252.GetBytes("ä€"), .. "x"u8];

        Assert.That(Decode(bytes, _windows1252), Is.EqualTo("Räksmörgås ä€x"));
    }

    [Test]
    public void AnAnsiByteThatStartsAUtf8SequenceAtTheEndIsDecodedInTheAnsiEncoding()
    {
        byte[] bytes = [.. "Räksmörgås "u8, .. _windows1252.GetBytes("ä")];

        Assert.That(IsText(bytes, _windows1252), Is.True);
        Assert.That(Decode(bytes, _windows1252), Is.EqualTo("Räksmörgås ä"));
    }

    [Test]
    public void Utf8WithAByteThatTheAnsiEncodingDoesNotDefineIsNotText()
    {
        Assert.That(IsText([.. "Räksmörgås "u8, 0x81], _windows1252), Is.False);
    }

    [Test]
    public void Utf8IsNotDecodedPartlyInADoubleByteAnsiEncoding()
    {
        byte[] bytes = [.. "Räksmörgås "u8, .. _shiftJis.GetBytes("テキスト")];

        Assert.That(Decode(bytes, _shiftJis), Is.EqualTo(_shiftJis.GetString(bytes)));
    }

    [TestCase(1252, "Äpfel, Öl – 5 €")]
    [TestCase(1250, "Łódź, Gdańsk – zażółć")]
    [TestCase(1251, "Привет, мир")]
    [TestCase(932, "日本語のテキスト")]
    public void TextAllInTheAnsiEncodingIsDetectedAsTheAnsiEncoding(int codePage, string text)
    {
        Encoding ansi = CodePagesEncodingProvider.Instance.GetEncoding(codePage)!;

        Assert.That(FileTypeClassifier.DetectTextEncoding(ansi.GetBytes(text), ansi)!.CodePage, Is.EqualTo(codePage));
    }

    [Test]
    public void TextAllInTheAnsiEncodingThatEndsWithWhatCouldStartAUtf8SequenceIsDetectedAsTheAnsiEncoding()
    {
        Assert.That(FileTypeClassifier.DetectTextEncoding(_windows1252.GetBytes("Äpfel, Öl, Räksmörgås, Bä"), _windows1252)!.CodePage, Is.EqualTo(1252));
    }

    [TestCase("Some text")]
    [TestCase("Räksmörgås – 日本語")]
    public void Utf8IsDetectedAsUtf8(string text)
    {
        Assert.That(FileTypeClassifier.DetectTextEncoding(new UTF8Encoding(false).GetBytes(text), _windows1252)!.CodePage, Is.EqualTo(Encoding.UTF8.CodePage));
    }

    [Test]
    public void Utf8WithBytesInASingleByteAnsiEncodingIsDetectedAsUtf8()
    {
        byte[] bytes = [.. "Räksmörgås, "u8, .. _windows1252.GetBytes("Äpfel – 5 €"), .. ", 日本語"u8];

        Assert.That(FileTypeClassifier.DetectTextEncoding(bytes, _windows1252)!.CodePage, Is.EqualTo(Encoding.UTF8.CodePage));
    }

    [Test]
    public void WhatIsNotTextHasNoTextEncoding()
    {
        Assert.That(FileTypeClassifier.DetectTextEncoding([0x41, 0x00, 0x42], _windows1252), Is.Null);
    }

    private static bool IsText(ReadOnlySpan<byte> sample, Encoding ansiEncoding) => FileTypeClassifier.DetectTextEncoding(sample, ansiEncoding) != null;

    // Decodes in the encoding detected for the bytes as their own sample.
    private static string Decode(byte[] bytes, Encoding ansiEncoding) =>
        FileTypeClassifier.DetectTextEncoding(bytes, ansiEncoding)!.DecodeText(bytes);

    [TestCase(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 })]
    [TestCase(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 })]
    [TestCase(new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 })]
    [TestCase(new byte[] { 0x42, 0x4D, 0x00 })]
    [TestCase(new byte[] { 0x52, 0x49, 0x46, 0x46, 0x00, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50 })]
    [TestCase(new byte[] { 0x49, 0x49, 0x2A, 0x00 })]
    [TestCase(new byte[] { 0x00, 0x00, 0x01, 0x00 })]
    [TestCase(new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70, 0x68, 0x65, 0x69, 0x63 })]
    public void ImageSignaturesAreRecognized(byte[] sample)
    {
        Assert.That(FileTypeClassifier.HasImageSignature(sample), Is.True);
    }

    [TestCase("notes.txt", "Some text", FileCategory.Text)]
    [TestCase("README", "Some text", FileCategory.Text)]
    [TestCase("notes.xyz", "Some text", FileCategory.Text)]
    [TestCase("meeting.ics", "BEGIN:VCALENDAR", FileCategory.Other)]
    [TestCase("friend.vcf", "BEGIN:VCARD", FileCategory.Other)]
    [TestCase("letter.eml", "Subject: Hello", FileCategory.Other)]
    [TestCase("document.pdf", "Some text", FileCategory.Other)]
    [TestCase("document.pdf", "%PDF-1.4", FileCategory.Pdf)]
    [TestCase("drawing.svg", "<svg></svg>", FileCategory.Other)]
    [TestCase("photo.png", "Some text", FileCategory.Other)]
    public void ClassifyUsesTheExtensionVerifiedByTheContent(string fileName, string content, FileCategory expected)
    {
        Assert.That(FileTypeClassifier.Classify(fileName, Encoding.ASCII.GetBytes(content), _windows1252), Is.EqualTo(expected));
    }

    [Test]
    public void ClassifyAcceptsAnyImageSignatureForAnImageExtension()
    {
        Assert.That(FileTypeClassifier.Classify("photo.png", [0xFF, 0xD8, 0xFF, 0xE0], _windows1252), Is.EqualTo(FileCategory.Image));
    }

    [Test]
    public void ClassifyRejectsAnUnrecognizedExtensionWithBinaryContent()
    {
        Assert.That(FileTypeClassifier.Classify("data.xyz", [0x41, 0xFF, 0x00, 0xFD], _windows1252), Is.EqualTo(FileCategory.Other));
    }

    [TestCase("meeting.ics")]
    [TestCase("meeting.vcs")]
    [TestCase("friend.vcf")]
    public void TextThatBelongsToAnApplicationIsNotATextExtension(string fileName)
    {
        Assert.That(FileTypeClassifier.IsTextExtension(fileName), Is.False);
    }

    [Test]
    public void ClassifyRejectsATextExtensionWithBinaryContent()
    {
        Assert.That(FileTypeClassifier.Classify("notes.txt", [0x41, 0xFF, 0x00, 0xFD], _windows1252), Is.EqualTo(FileCategory.Other));
    }

    [Test]
    public void ClassifyAcceptsAnsiTextForATextExtension()
    {
        Assert.That(FileTypeClassifier.Classify("notes.txt", _windows1252.GetBytes("Äpfel, Öl – 5 €"), _windows1252), Is.EqualTo(FileCategory.Text));
    }
}
