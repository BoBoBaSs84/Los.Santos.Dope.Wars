using BB84.SourceGenerators.Attributes;

namespace LSDW.Abstractions;

internal partial interface IFileProvider;

[GenerateAbstraction(typeof(File), typeof(IFileProvider), typeof(FileProvider))]
internal sealed partial class FileProvider;
