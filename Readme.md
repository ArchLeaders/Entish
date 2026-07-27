# **!**[Entish](https://tolkiengateway.net/wiki/Entish)

[![License](https://img.shields.io/badge/License-MIT-blue.svg?color=6230bf&style=for-the-badge)](https://github.com/ArchLeaders/Entish/blob/master/License.md) [![Downloads](https://img.shields.io/github/v/tag/ArchLeaders/Entish?label=NuGet&logo=NuGet&color=004880&style=for-the-badge)](https://www.nuget.org/packages/Entish)

<b>!</b>Entish, or <ins>**Not** Entish</ins>, is an endian switching utility for inline high-performance byte-swapping.

## Known Issues

- Source-generated swapping is not supported for nested structs and structs with generics.
- Align functions in versions prior to `1.1.0` unexpectedly returned the alignment offset not the aligned value.