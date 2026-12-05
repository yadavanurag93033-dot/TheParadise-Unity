# THE PARADISE — Zero-Budget Phone-Only Android APK Build Guide

Because you only have an Android smartphone and zero budget, this project includes an automated **GitHub Actions + GameCI** cloud build workflow (`.github/workflows/build-android-apk.yml`) that compiles the Android ARM64 `.apk` in the cloud for free—no PC required.

## Step-by-Step (From Your Android Phone Browser)
1. **Create a Free GitHub Account** at `github.com` and create a new repository named `TheParadise-Unity`.
2. **Upload the Extracted Project Files** from `TheParadise_v1.0_FinalReleasePackage.zip` to your repository's `main` branch.
3. **Add Optional Audio Assets (Included in Chat):**
   - Place the generated Hindi intro voiceover WAV into `Assets/Resources/Audio/VO/Intro_02_Anurag.wav`.
   - Place the generated Heroic Action theme audio into `Assets/Resources/Audio/TheParadise_HeroicTheme.wav`.
4. **Add Free Unity Personal License Secrets** in GitHub (`Settings > Secrets and variables > Actions`):
   - `UNITY_EMAIL`, `UNITY_PASSWORD`, and `UNITY_LICENSE` (generated free via GameCI's activation workflow).
5. **Run the Build:** Open the **Actions** tab on GitHub -> click **Build THE PARADISE Android ARM64 APK** -> tap **Run workflow**.
6. **Download Your APK:** Once the green checkmark appears, scroll to **Artifacts** and download **`THE_PARADISE_v1.0_Android_ARM64_APK`**.
