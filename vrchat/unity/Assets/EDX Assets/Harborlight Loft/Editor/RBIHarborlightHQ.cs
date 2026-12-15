// RBI Harborlight Loft: the RBIndustries headquarters tower, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's tower builder (CozyStageHPrepRBITower): the tallest building in the town, at (29, 75.5) turned
// to face the loft. A wide stone base, a stepped upper block and a crown, cornices and corner piers, about two-thirds of the
// windows lit and a bright lobby band, the RBINDUSTRIES sign on a steel frame at the front of the upper roof, a lit roundel on
// the crown, and a mast with a warm beacon. The original's sign used the creator's own banner and icon images; this package
// writes the wordmark in glowing text instead, so swap in your own sign if you have one. Scenery only: no colliders, no Udon.
#if UNITY_EDITOR
using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        static readonly Vector3 HQAt = new Vector3(29f, 0f, 75.5f);
        const float HQYaw = -164.1f, HQGround = 1.3f, HQTallestTown = 19.8f;

        [MenuItem(Menu + "RBIndustries HQ Tower", false, 37)]
        public static void HQ()
        {
            var part = Part("RBIndustries HQ Tower").transform;
            part.SetPositionAndRotation(HQAt, Quaternion.Euler(0f, HQYaw, 0f));
            Material body = Std("Mat_HQ_Body", new Color(0.18f, 0.16f, 0.17f), 0.2f, 0f, null);
            Material trim = Std("Mat_HQ_StoneTrim", new Color(0.25f, 0.23f, 0.21f), 0.15f, 0f, null);
            Material w1 = Std("Mat_HQ_WindowWarm2700K", new Color(0.1f, 0.08f, 0.05f), 0.8f, 0f, null);
            Material w2 = Std("Mat_HQ_WindowAmber3200K", new Color(0.1f, 0.08f, 0.06f), 0.8f, 0f, null);
            Material w3 = Std("Mat_HQ_WindowCurtain2400K", new Color(0.1f, 0.07f, 0.05f), 0.8f, 0f, null);
            Material lobby = Std("Mat_HQ_LobbyGlow", new Color(0.12f, 0.1f, 0.07f), 0.8f, 0f, null);
            Material frame = Std("Mat_HQ_SignFrame", new Color(0.2f, 0.19f, 0.19f), 0.6f, 0.6f, null);
            Material board = Std("Mat_HQ_SignBoard", new Color(0.04f, 0.035f, 0.04f), 0.4f, 0f, null);
            Material roundel = Std("Mat_HQ_Roundel", new Color(0.08f, 0.2f, 0.22f), 0.5f, 0f, null);
            Material beacon = Std("Mat_HQ_Beacon", new Color(0.2f, 0.05f, 0.02f), 0.5f, 0f, null);
            Emissive(w1, new Color(1.4f, 1.0f, 0.62f), null);
            Emissive(w2, new Color(1.1f, 0.78f, 0.45f), null);
            Emissive(w3, new Color(0.9f, 0.55f, 0.3f), null);
            Emissive(lobby, new Color(2.2f, 1.6f, 1.0f), null);
            Emissive(roundel, new Color(0.25f, 0.75f, 0.8f), null);
            Emissive(beacon, new Color(2.6f, 1.1f, 0.42f), null);

            float Hn = HQTallestTown - HQGround, Ht = 1.55f * Hn;   // the crown stands 1.55 x the next tallest block
            const float W0 = 14f, D0 = 12f, W1 = 10.6f, D1 = 9f, Wc = 6.2f, Dc = 5.2f, signW = 15.4f, signH = 1.83f, rRound = 2.55f;
            float yCrown = Ht, yRoundC = yCrown - 3.1f, ySignTop = yRoundC - rRound - 0.35f, ySignBot = ySignTop - signH, yUpper = ySignBot - 0.55f, yBase = Mathf.Min(0.6f * Ht, yUpper - 6.5f);
            Func<float, float> Y = y => HQGround + y;
            var g = new Multi(); MeshBuilder b = g.mb;
            g.Use(body);
            b.Box(new Vector3(0f, (Y(yBase) - 1.5f) * 0.5f, 0f), new Vector3(W0, Y(yBase) + 1.5f, D0));
            b.Box(new Vector3(0f, Y(yUpper) - (yUpper - yBase) * 0.5f, -0.6f), new Vector3(W1, yUpper - yBase, D1));
            b.Box(new Vector3(0f, Y(yCrown) - (yCrown - yUpper) * 0.5f, -1.6f), new Vector3(Wc, yCrown - yUpper, Dc));
            g.Use(trim);
            b.Box(new Vector3(0f, Y(yBase) + 0.25f, 0f), new Vector3(W0 + 0.7f, 0.5f, D0 + 0.7f));
            b.Box(new Vector3(0f, Y(3.9f), 0f), new Vector3(W0 + 0.3f, 0.35f, D0 + 0.3f));
            b.Box(new Vector3(0f, Y(yUpper) + 0.2f, -0.6f), new Vector3(W1 + 0.5f, 0.4f, D1 + 0.5f));
            b.Box(new Vector3(0f, Y(yCrown) + 0.2f, -1.6f), new Vector3(Wc + 0.4f, 0.4f, Dc + 0.4f));
            foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * (W0 * 0.5f - 0.35f), (Y(yBase) - 1.5f) * 0.5f, D0 * 0.5f + 0.12f), new Vector3(0.7f, Y(yBase) + 1.5f, 0.24f));

            // Windows, about two-thirds lit (denser than the neighbours).
            var rnd = new System.Random(2718);
            Action<float, float, float, float, Vector3, Vector3, float> facade = (wFace, y0, y1, offset, nrm, right, dz) =>
            {
                int cols = Mathf.FloorToInt((wFace - 1.6f) / 1.9f), rows = Mathf.FloorToInt((y1 - y0) / 3.1f);
                for (int rI = 0; rI < rows; rI++)
                    for (int cI = 0; cI < cols; cI++)
                    {
                        if (rnd.NextDouble() > 0.66) continue;
                        double pick = rnd.NextDouble(); g.Use(pick < 0.55 ? w1 : pick < 0.85 ? w2 : w3);
                        float cx = (cI - (cols - 1) * 0.5f) * 1.9f, cy = Y(y0 + 1.2f + rI * 3.1f);
                        Vector3 c0 = nrm * offset + right * cx + Vector3.up * cy + new Vector3(0f, 0f, dz), hr = right * 0.55f, hu = Vector3.up * 0.75f;
                        b.Quad(b.Vert(c0 - hr - hu, nrm, Vector2.zero), b.Vert(c0 + hr - hu, nrm, Vector2.zero), b.Vert(c0 + hr + hu, nrm, Vector2.zero), b.Vert(c0 - hr + hu, nrm, Vector2.zero));
                    }
            };
            facade(W0, 4.3f, yBase - 0.3f, D0 * 0.5f + 0.03f, Vector3.forward, Vector3.right, 0f);
            facade(D0, 4.3f, yBase - 0.3f, W0 * 0.5f + 0.03f, Vector3.right, Vector3.back, 0f);
            facade(D0, 4.3f, yBase - 0.3f, W0 * 0.5f + 0.03f, Vector3.left, Vector3.forward, 0f);
            facade(W0, 4.3f, yBase - 0.3f, D0 * 0.5f + 0.03f, Vector3.back, Vector3.left, 0f);
            facade(W1, yBase + 0.6f, yUpper - 0.2f, D1 * 0.5f + 0.03f, Vector3.forward, Vector3.right, -0.6f);
            facade(D1, yBase + 0.6f, yUpper - 0.2f, W1 * 0.5f + 0.03f, Vector3.right, Vector3.back, -0.6f);
            facade(D1, yBase + 0.6f, yUpper - 0.2f, W1 * 0.5f + 0.03f, Vector3.left, Vector3.forward, -0.6f);
            // The lobby band at street level, on three sides.
            g.Use(lobby);
            foreach (var f in new[] { (Vector3.forward, Vector3.right, W0 - 1.6f, D0 * 0.5f + 0.04f), (Vector3.right, Vector3.back, D0 - 1.2f, W0 * 0.5f + 0.04f), (Vector3.left, Vector3.forward, D0 - 1.2f, W0 * 0.5f + 0.04f) })
            {
                Vector3 c0 = f.Item1 * f.Item4 + Vector3.up * Y(2.05f), hr = f.Item2 * (f.Item3 * 0.5f), hu = Vector3.up * 1.55f;
                b.Quad(b.Vert(c0 - hr - hu, f.Item1, Vector2.zero), b.Vert(c0 + hr - hu, f.Item1, Vector2.zero), b.Vert(c0 + hr + hu, f.Item1, Vector2.zero), b.Vert(c0 - hr + hu, f.Item1, Vector2.zero));
            }

            // The rooftop sign: a dark board on a slim steel frame at the front of the upper roof.
            float zSign = D1 * 0.5f - 0.6f + 0.15f, ySc = Y((ySignTop + ySignBot) * 0.5f);
            g.Use(frame);
            b.Box(new Vector3(0f, ySc, zSign - 0.16f), new Vector3(signW + 0.3f, signH + 0.3f, 0.26f));
            foreach (float lx in new[] { -0.42f, -0.14f, 0.14f, 0.42f })
            {
                float yFoot = Mathf.Abs(lx * signW) > W1 * 0.5f - 0.2f ? yBase : yUpper;   // the outer legs stand on the base roof
                b.Box(new Vector3(lx * signW, (Y(yFoot) + Y(ySignBot)) * 0.5f, zSign - 0.2f), new Vector3(0.16f, ySignBot - yFoot + 0.05f, 0.16f));
            }
            b.Box(new Vector3(0f, Y(ySignBot) - 0.08f, zSign - 0.05f), new Vector3(signW + 0.3f, 0.12f, 0.3f));
            g.Use(board); b.Box(new Vector3(0f, ySc, zSign - 0.02f), new Vector3(signW, signH, 0.02f));

            // The roundel on the crown, with a steel rim.
            float zR = -1.6f + Dc * 0.5f + 0.06f, yR = Y(yRoundC);
            g.Use(roundel);
            const int SEG = 40;
            int cen = b.Vert(new Vector3(0f, yR, zR), Vector3.forward, new Vector2(0.5f, 0.5f));
            for (int k = 0; k < SEG; k++)
            {
                float a0 = Mathf.PI * 2f * k / SEG, a1 = Mathf.PI * 2f * (k + 1) / SEG;
                b.Tri(cen, b.Vert(new Vector3(Mathf.Cos(a0) * rRound, yR + Mathf.Sin(a0) * rRound, zR), Vector3.forward, Vector2.zero), b.Vert(new Vector3(Mathf.Cos(a1) * rRound, yR + Mathf.Sin(a1) * rRound, zR), Vector3.forward, Vector2.zero));
            }
            g.Use(frame);
            {
                float r0 = rRound - 0.02f, r1 = rRound + 0.22f, zf = zR + 0.09f, zb = zR - 0.08f;
                Vector3 cR = new Vector3(0f, yR, 0f);
                for (int k = 0; k < SEG; k++)
                {
                    float a0 = Mathf.PI * 2f * k / SEG, a1 = Mathf.PI * 2f * (k + 1) / SEG;
                    Vector3 d0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f), d1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f), dm = (d0 + d1).normalized, F = Vector3.forward;
                    b.Quad(b.Vert(cR + d0 * r0 + F * zf, F, Vector2.zero), b.Vert(cR + d1 * r0 + F * zf, F, Vector2.zero), b.Vert(cR + d1 * r1 + F * zf, F, Vector2.zero), b.Vert(cR + d0 * r1 + F * zf, F, Vector2.zero));
                    b.Quad(b.Vert(cR + d0 * r1 + F * zb, dm, Vector2.zero), b.Vert(cR + d1 * r1 + F * zb, dm, Vector2.zero), b.Vert(cR + d1 * r1 + F * zf, dm, Vector2.zero), b.Vert(cR + d0 * r1 + F * zf, dm, Vector2.zero));
                }
                b.Push(Matrix4x4.Translate(new Vector3(0f, Y(yCrown) + 0.4f, -1.6f)), () => b.Cylinder(0.2f, 0.08f, 0f, 6.5f, 10, true));
            }
            g.Use(beacon); b.Sphere(new Vector3(0f, Y(yCrown) + 7.1f, -1.6f), 0.42f, 8);
            GameObject go = EmitFar(g, part, "HL_HQ_Tower");
            if (go != null) go.GetComponent<MeshRenderer>().lightProbeUsage = LightProbeUsage.BlendProbes;

            HQText(part, "Wordmark", "RBINDUSTRIES", new Vector3(0f, ySc, zSign + 0.005f), new Vector2(signW - 0.6f, signH - 0.3f), new Color(1f, 0.9f, 0.75f));
            HQText(part, "Roundel", "RB", new Vector3(0f, yR, zR + 0.02f), new Vector2(rRound * 1.3f, rRound * 0.9f), new Color(1f, 0.95f, 0.85f));
            Done(part.gameObject, "RBIndustries HQ Tower: the tallest building in town, at (29, 75.5) facing the loft, " + (Ht + 7.5f).ToString("0") +
                                  " m to the beacon, with the RBINDUSTRIES sign and the lit roundel. The sign is glowing text: swap in your own artwork if you have it.");
        }

        /// Glowing text on the tower's front (the tower faces local +z; the text reads from in front of it).
        static void HQText(Transform tower, string name, string text, Vector3 local, Vector2 size, Color c)
        {
            var go = new GameObject(name);
            go.transform.SetParent(tower, false);
            go.transform.localPosition = local;
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var t = go.AddComponent<TextMeshPro>();
            t.text = text; t.alignment = TextAlignmentOptions.Center; t.color = c;
            t.enableAutoSizing = true; t.fontSizeMin = 0.5f; t.fontSizeMax = 40f; t.characterSpacing = 8f;
            t.rectTransform.sizeDelta = size;
            go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
#endif
