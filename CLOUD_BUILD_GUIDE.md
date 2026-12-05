# Phone-Only Cloud Android APK Build Guide (No PC Required)

This Unity 2022.3.42f1 + URP project can be compiled into a signed Android `.apk` completely from your Android phone using **GitHub + GitHub Actions (`game-ci/unity-builder`)**.

## Step 1: Upload Project to GitHub (from Android Browser)
1. Create a free GitHub account and a new repository (e.g., `wild-life-survival-unity`).
2. Unzip `WildLifeSurvival_Unity_Phase1.zip` on your phone (or upload via GitHub mobile/browser or a cloud git client) so `Assets/`, `Packages/`, `ProjectSettings/`, and `.github/` are at the repository root.

## Step 2: Activate Free Unity Personal License (No PC Needed)
1. Open the **Actions** tab in your GitHub repository.
2. Run workflow **`1 - Request Unity License Activation File (.alf)`**.
3. Download the generated `.alf` artifact to your phone.
4. Visit `https://license.unity3d.com/manual`, sign in with your free Unity account, upload the `.alf` file, select **Unity Personal**, and download the resulting **`Unity_v2022.x.ulf`** file.

## Step 3: Add Required GitHub Secrets
Go to **Repository -> Settings -> Secrets and variables -> Actions -> New repository secret** and add:

| Secret Name | Value |
|---|---|
| `UNITY_LICENSE` | Full XML text contents of your `Unity_v2022.x.ulf` file |
| `UNITY_EMAIL` | Your Unity account email |
| `UNITY_PASSWORD` | Your Unity account password |
| `ANDROID_KEYSTORE_BASE64` | Base64 string of your Android `.keystore` (optional for debug APK; required for signed release APK) |
| `ANDROID_KEYSTORE_PASS` | Your keystore password |
| `ANDROID_KEYALIAS_NAME` | Your key alias name |
| `ANDROID_KEYALIAS_PASS` | Your key alias password |

*(Note: Android SDK, NDK, OpenJDK, and IL2CPP are pre-installed automatically inside the `game-ci/unity-builder` Docker image — you do NOT need to install Android SDK manually. If you want an unsigned debug test APK first without creating a keystore, remove the 5 `androidKeystore*` lines in `.github/workflows/android-build.yml`.)*

## Step 4: Run the Cloud Build & Download APK
1. Open **Actions -> `2 - Build Android APK (WILD LIFE SURVIVAL - Phase 1)` -> Run workflow**.
2. Wait ~10–18 minutes for the cloud runner to import packages, compile IL2CPP ARM64, and package the `.apk`.
3. Once the workflow shows a green checkmark, download **`WildLifeSurvival-Phase1-Android-APK`** from Artifacts directly to your Android phone and install it!
