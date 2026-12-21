namespace Easy_Core_Test.Tools;

/// <summary>
/// Tests for <see cref="MimeTypeMap"/>.
/// </summary>
public class MimeTypeMapTests
{
	[Theory]
	[InlineData("file.txt", "text/plain")]
	[InlineData("file.json", "application/json")]
	[InlineData("file.pdf", "application/pdf")]
	[InlineData("file.png", "image/png")]
	[InlineData(".html", "text/html")]
	public void GetMimeType_ReturnsExpectedMime(string fileName, string expected)
	{
		Assert.Equal(expected, MimeTypeMap.GetMimeType(fileName));
	}

	[Fact]
	public void GetMimeType_UnknownReturnsDefault()
	{
		var result = MimeTypeMap.GetMimeType("file.thisisnotreal");

		Assert.False(string.IsNullOrEmpty(result));
	}

	[Fact]
	public void GetFileTypes_ReturnsExtensionsForMime()
	{
		var types = MimeTypeMap.GetFileTypes("text/plain").ToList();

		Assert.NotEmpty(types);
		Assert.Contains(".txt", types);
	}

	[Fact]
	public void AddCustomType_ValidExtension_RegistersAndResolvesMimeType()
	{
		var extension = $".custom{Guid.NewGuid():N}";
		var mimeType = $"application/x-custom-{Guid.NewGuid():N}";

		var added = MimeTypeMap.AddCustomType(extension, mimeType);

		Assert.True(added);
		Assert.Equal(mimeType, MimeTypeMap.GetMimeType($"file{extension}"));
		Assert.Equal(mimeType, MimeTypeMap.GetMimeType(extension));
		Assert.Equal(mimeType, MimeTypeMap.GetMimeType($"FILE{extension.ToUpperInvariant()}"));
		Assert.Contains(extension, MimeTypeMap.GetFileTypes(mimeType));
	}

	[Fact]
	public void AddCustomType_DuplicateCustomExtension_DoesNotOverwrite()
	{
		var suffix = Guid.NewGuid().ToString("N");
		var extension = $".dup{suffix}";
		var firstMimeType = $"application/x-first-{suffix}";
		var secondMimeType = $"application/x-second-{suffix}";

		Assert.True(MimeTypeMap.AddCustomType(extension, firstMimeType));
		Assert.False(MimeTypeMap.AddCustomType(extension, secondMimeType));
		Assert.False(MimeTypeMap.AddCustomType(extension.ToUpperInvariant(), secondMimeType));
		Assert.False(MimeTypeMap.AddCustomType($"dup{suffix}", secondMimeType));

		Assert.Equal(firstMimeType, MimeTypeMap.GetMimeType($"file{extension}"));
		Assert.Empty(MimeTypeMap.GetFileTypes(secondMimeType));
	}

	[Theory]
	[InlineData(".txt")]
	[InlineData("txt")]
	public void AddCustomType_BuiltInExtension_DoesNotOverwrite(string extension)
	{
		var added = MimeTypeMap.AddCustomType(extension, "application/x-override");

		Assert.False(added);
		Assert.Equal("text/plain", MimeTypeMap.GetMimeType("file.txt"));
	}

	[Fact]
	public void AddCustomType_ExtensionWithoutLeadingDot_NormalizesWithLeadingDot()
	{
		var rawExtension = $"norm{Guid.NewGuid():N}";
		var expectedExtension = $".{rawExtension}";
		var mimeType = $"application/x-norm-{Guid.NewGuid():N}";

		var added = MimeTypeMap.AddCustomType(rawExtension, mimeType);

		Assert.True(added);
		Assert.Equal(mimeType, MimeTypeMap.GetMimeType($"file{expectedExtension}"));
		Assert.Equal(mimeType, MimeTypeMap.GetMimeType(expectedExtension));
		Assert.Contains(expectedExtension, MimeTypeMap.GetFileTypes(mimeType));
	}

	[Fact]
	public void AddCustomType_FileNameWithoutLeadingDot_NormalizesToLastSegment()
	{
		var suffix = Guid.NewGuid().ToString("N");
		var fileName = $"archive.tar.seg{suffix}";
		var expectedExtension = $".seg{suffix}";
		var mimeType = $"application/x-seg-{suffix}";

		var added = MimeTypeMap.AddCustomType(fileName, mimeType);

		Assert.True(added);
		Assert.Equal(mimeType, MimeTypeMap.GetMimeType($"other{expectedExtension}"));
		Assert.Contains(expectedExtension, MimeTypeMap.GetFileTypes(mimeType));
	}

	[Theory]
	[InlineData("")]
	[InlineData(".")]
	[InlineData("a")]
	public void AddCustomType_InvalidExtensionLength_ThrowsArgumentException(string extension)
	{
		Assert.Throws<ArgumentException>("extension", () => MimeTypeMap.AddCustomType(extension, "application/x-custom"));
	}

	[Fact]
	public void AddCustomType_InvalidFileNameCharactersInExtension_ThrowsArgumentException()
	{
		foreach (var invalidChar in Path.GetInvalidFileNameChars())
		{
			var extension = $".ext{invalidChar}bad";
			Assert.Throws<ArgumentException>("extension", () => MimeTypeMap.AddCustomType(extension, "application/x-custom"));
		}
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public void AddCustomType_NullOrWhitespaceMimeType_ThrowsArgumentNullException(string? mimeType)
	{
		var extension = $".invalidmime{Guid.NewGuid():N}";

		Assert.Throws<ArgumentNullException>("mimeType", () => MimeTypeMap.AddCustomType(extension, mimeType!));
	}
}
