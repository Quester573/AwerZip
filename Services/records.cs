using System;
using System.Collections.Generic;
using System.Text;

namespace AwerZip.Services;

#if ANDROID
public sealed record PhotoFile(string Name, Android.Net.Uri Uri);
#else
public sealed record PhotoFile(string Name, String Uri);
#endif
public sealed record PhotoFolder(string AbsolutePath, IList<PhotoFile> Files);

public sealed record PackedFile(string Name);
