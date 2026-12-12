using System.Collections;
using UnityEngine;

namespace CloudHop
{
    public sealed partial class GameUI
    {
        Coroutine castleEntrance;
        SpriteRenderer playerArt, entranceArt;
        Camera entranceCamera;
        float originalZoom;
        PerfectLandingZone finishMark;
        readonly System.Collections.Generic.List<Renderer> hiddenRewards = new();
        readonly Sprite[,] arrivalFrames = new Sprite[3,4];

        // Sheet rows follow the character selection order. Pivots are between the
        // boots, not the cell centres (scarves and tails extend to the left).
        Sprite ArrivalFrame(int pose)
        {
            int row = Mathf.Clamp(selectedCharacter,0,2);
            if (arrivalFrames[row,0] == null)
            {
                var sheet = Resources.Load<Texture2D>("CastleArrival");
                int[,] feet = { {220,565,909,1257}, {231,581,917,1268}, {239,578,923,1270} };
                int[] baseline = {351,713,1077};
                float cell = sheet.width / 4f;
                for (int col=0;col<4;col++)
                {
                    var rect = new Rect(col*cell, (2-row)*cell, cell, cell);
                    var pivot = new Vector2(feet[row,col]/362f-col, row+1-baseline[row]/362f);
                    var frame = Sprite.Create(sheet,rect,pivot,cell/1.26f,0,SpriteMeshType.FullRect);
                    frame.name = col == 0 ? "Victory" : "Walk " + col;
                    arrivalFrames[row,col] = frame;
                }
            }
            return arrivalFrames[row,pose];
        }

        void ResetEntrance()
        {
            if (castleEntrance != null) StopCoroutine(castleEntrance);
            castleEntrance = null;
            if (playerArt != null) playerArt.forceRenderingOff = false;
            if (entranceArt != null) Destroy(entranceArt.gameObject);
            if (entranceCamera != null) entranceCamera.orthographicSize = originalZoom;
            entranceCamera = null;
            foreach (var art in hiddenRewards) if (art != null) art.forceRenderingOff = false;
            hiddenRewards.Clear();
            if (finishMark != null) finishMark.SetMarkerVisible(true);
            finishMark = null;
            if (stages != null && stages.Doors != null)
            {
                stages.Doors.SetOpen(0);
                stages.Doors.SetShadow(Vector3.zero,0,false);
            }
        }

        IEnumerator EnterCastle()
        {
            var gate = stages.CastleGate.position;
            // The game is frozen. Clear nearby pickup flashes and the landing
            // reticle from the shot without changing collection or score state.
            var course = stages.CurrentCourse;
            finishMark = course.Platforms[course.JumpCount].GetComponent<PerfectLandingZone>();
            if (finishMark != null) finishMark.SetMarkerVisible(false);
            foreach (var reward in course.GetComponentsInChildren<CloudCoin>())
            {
                if (Mathf.Abs(reward.transform.position.x-gate.x) > 12f) continue;
                foreach (var art in reward.GetComponentsInChildren<Renderer>())
                {
                    if (art.forceRenderingOff) continue;
                    hiddenRewards.Add(art);
                    art.forceRenderingOff = true;
                }
            }
            Vector3 start = playerArt.transform.position;
            start.y = gate.y + .075f;
            var skin = assets.characters[selectedCharacter];
            entranceArt = new GameObject("Entering Castle").AddComponent<SpriteRenderer>();
            entranceArt.sharedMaterial = playerArt.sharedMaterial;
            entranceArt.sortingLayerID = playerArt.sortingLayerID;
            entranceArt.sortingOrder = Mathf.Max(40,playerArt.sortingOrder);
            entranceArt.color = skin.tint;
            playerArt.forceRenderingOff = true;

            entranceCamera = stages.GameCamera;
            originalZoom = entranceCamera.orthographicSize;
            var view = entranceCamera.transform.position;
            var focus = new Vector3(gate.x,gate.y+1.95f,view.z);
            float zoom = Mathf.Max(2.85f, 3.0f / entranceCamera.aspect);
            // The ranking clock runs during the transition. Keep the same
            // duration for centre and edge landings, varying only the cadence.
            const float openAt = .46f, walkAt = 1.02f, closeAt = 2.22f;
            float approach = Mathf.Abs(start.x - gate.x);
            int steps = 5 + Mathf.Clamp(Mathf.RoundToInt(approach*1.25f),0,2);
            float stride = (closeAt - walkAt) / steps;
            int lastStep = -1;
            bool opened = false, closing = false;
            stages.Doors.SetShadow(start,1,false);
            float time = 0;
            while (time < closeAt + .44f)
            {
                float pan = Mathf.SmoothStep(0,1,time/.79f);
                entranceCamera.transform.position = Vector3.Lerp(view,focus,pan);
                entranceCamera.orthographicSize = Mathf.Lerp(originalZoom,zoom,pan);
                if (time >= openAt && !opened)
                {
                    opened = true;
                    CloudAudio.Cue("doorOpen_1",.55f);
                }
                if (time >= closeAt && !closing)
                {
                    closing = true;
                    CloudAudio.Cue("bookClose",.32f);
                }
                stages.Doors.SetOpen(closing ? Mathf.SmoothStep(1,0,(time-closeAt)/.42f)
                    : Mathf.SmoothStep(0,1,(time-openAt)/.55f));

                if (time < walkAt)
                {
                    entranceArt.sprite = time < .12f ? (skin.landingSprite ?? skin.chargeSprite ?? skin.sprite)
                        : time < .88f ? ArrivalFrame(0) : ArrivalFrame(2);
                    float cheer = Mathf.Clamp01((time-.12f)/.32f);
                    entranceArt.transform.position = start + Vector3.up * (.16f*4*cheer*(1-cheer));
                }
                else
                {
                    float beat = Mathf.Min(steps,(time-walkAt)/stride);
                    int step = Mathf.FloorToInt(beat);
                    float phase = beat-step;
                    if (step > lastStep)
                    {
                        lastStep = step;
                        if (step > 0) CloudAudio.Cue("footstep00",.24f);
                    }
                    entranceArt.sprite = phase < .22f || phase > .82f ? ArrivalFrame(2)
                        : ArrivalFrame(step%2 == 0 ? 1 : 3);
                    // Approach the threshold before walking down the carpet. The
                    // doors cover the fully opaque actor once both feet are inside.
                    float align = Mathf.Clamp01(beat / (steps-3f));
                    float depth = Mathf.Clamp01((beat-(steps-4f))/4f);
                    float sway = .032f * Mathf.Sin(beat*Mathf.PI);
                    float lift = .042f * Mathf.Sin(phase*Mathf.PI);
                    entranceArt.transform.position = new Vector3(Mathf.Lerp(start.x,gate.x,align)+sway,
                        Mathf.Lerp(start.y,gate.y+.29f,align)+depth*.76f+lift,gate.z);
                    entranceArt.transform.localScale = Vector3.one * Mathf.Lerp(1,.78f,depth);
                    stages.Doors.SetShadow(entranceArt.transform.position-Vector3.up*lift,
                        entranceArt.transform.localScale.x,depth >= .72f);
                    if (depth >= .72f) entranceArt.sortingOrder = -11;
                }
                yield return null;
                time += Time.unscaledDeltaTime;
            }
            stages.Doors.SetOpen(0);
            stages.Doors.SetShadow(Vector3.zero,0,false);
            Destroy(entranceArt.gameObject);
            castleEntrance = null;
            ShowResult(GameState.StageClear);
        }
    }
}
