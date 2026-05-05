# Third Party Notices

MGKit — Mobile Game Framework **does not bundle any third-party source code, SDKs, binaries, fonts, audio, or art**. All runtime code is original work owned by Rinval Games.

## Optional integrations (NOT bundled)

The kit contains adapter code that binds to the following SDKs **at runtime via reflection**, so MGKit compiles and runs whether or not these SDKs are present in the importing project. None of their source, binaries, or trademarks are included in this package.

- **Google User Messaging Platform (UMP)** — used only if the buyer installs the Google Mobile Ads Unity plugin and defines the `RINVAL_MGKIT_UMP` scripting symbol. See https://developers.google.com/admob/unity/privacy.
- **Apple App Tracking Transparency** — `AttHelper` is a stub. Buyers integrate their preferred ATT plugin.

If you redistribute a project built on top of MGKit that **also** ships any of the above SDKs, that redistribution is governed by those SDKs' own licenses. MGKit imposes no additional restriction.
