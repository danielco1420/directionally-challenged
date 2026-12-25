# Workshop upload plan: Directionally Challenged

Nothing has been uploaded. The rules below come from reading the upload code in
your installed game (v1.11.8), unless marked otherwise.

## Before the first upload
1. **Finish testing** (see TEST_LATER.md).
2. **Unique ID: done.** The ID is `directionallychallenged`. Don't change it once
   published. The uploader fails if another author already uses an ID.
3. **Edit modinfo.json:**
   - `authors`: done, "DannoBoy"
   - `description`: final text; `<LINE>` starts a new line
   - `tags`: for example `["Accessibility", "Tools"]`. Check the exact names in the
     tag filter on the Rain World Workshop page (not confirmed).
   - `version`: "1.0" or keep the current number
4. **Thumbnail: done.** `thumbnail.png`, 1280x720, installed with the mod.
5. **Keep the mod folder clean.** Everything in it gets uploaded. It should hold
   only `modinfo.json`, `thumbnail.png` and `plugins\ArrowSignals.dll`.

## Upload
1. Start Steam, then Rain World.
2. Open Remix, select Directionally Challenged, click the upload (up arrow) button.
3. If asked, accept the Workshop agreement, then press Continue.
4. Wait for the success message. It offers to open the Workshop page.

## After the first upload
1. A new item is **Unlisted**: only people with the link can find it.
2. On the Workshop page, check the title, description, picture and tags.
3. Add screenshots of the arrows there.
4. Test the Workshop copy: subscribe, and move your local mod folder out of
   `StreamingAssets\mods` for the test so you know which copy is running.
   Put it back afterwards.
5. Ask a friend to subscribe using the link and try it.
6. When happy, set visibility to **Public**.

## Updating later
1. Raise `version`, rebuild, and upload again from the same local folder.
2. Each upload replaces the title, description, tags and picture on Steam with the
   ones in the mod folder. Make text changes in modinfo.json, not on the website.

## Good to say in the description
- Arrows appear only on the screen of the computer running the mod. They work for
  couch co-op, screen sharing and Steam Remote Play, not across two PCs.
- Default buttons: I J K L, or the right stick. Change them in the Remix settings.
