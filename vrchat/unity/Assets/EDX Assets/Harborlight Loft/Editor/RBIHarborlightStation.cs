// RBI Harborlight Loft: Harborlight Central, the railway station, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's station builder (CozyMegaPolishWorld, section 13a): an elevated station on the viaduct's last
// spans at the town end. Two 38 m side platforms with light edge coping, stone parapets and corbels under the overhang; a pitched
// slate trainshed canopy on twelve steel columns with a glazed ridge, ten pendant lamps and two platform-end lamps; and a brick
// station building on a stone street-level hall at the end of the line, with warm windows, a glowing street entrance, the
// HARBORLIGHT CENTRAL sign and a clock on the harbour gable. The bridge's granite portal, where the train disappears, stands as
// the archway at the end of the platforms. Scenery only: no colliders, no lights.
#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        [MenuItem(Menu + "Harborlight Central (Station)", false, 40)]
        public static void Station()
        {
            var part = Part("Harborlight Central").transform;
            LoftMats lm = LoftMaterials();
            Material stone = TexMat("Mat_Station_Stone", StoneSpeckleTex("Tex_Station_Stone", new Color(0.52f, 0.47f, 0.42f), 131), 1f / 1.5f, 1f / 1.5f, 0.1f);
            Material pave = TexMat("Mat_Station_Paving", FlagstoneTex("Tex_Station_Paving", new Color(0.44f, 0.43f, 0.41f), 2, 133), 1f / 1.2f, 1f / 1.2f, 0.15f);
            Material brick = TexMat("Mat_Station_Brick", BrickTex("Tex_PierHouse_Brick"), 1f / 1.2f, 1f / 0.6f, 0.1f);
            brick.color = new Color(1.0f, 0.86f, 0.8f);
            Material slate = lm.slate;
            Material steel = Std("Mat_Station_Steel", new Color(0.13f, 0.14f, 0.15f), 0.4f, 0.5f, null);
            Material win = Std("Mat_Station_WindowGlow", new Color(1f, 0.82f, 0.56f), 0.6f, 0f, null);
            Material lamp = Std("Mat_Station_LampGlow", new Color(1f, 0.9f, 0.74f), 0.6f, 0f, null);
            Material glass = Std("Mat_Station_RoofGlass", new Color(0.45f, 0.47f, 0.46f), 0.9f, 0f, null);
            Material edge = Std("Mat_Station_PlatformEdge", new Color(0.86f, 0.8f, 0.6f), 0.2f, 0f, null);
            Material board = Std("Mat_Station_SignBoard", new Color(0.07f, 0.055f, 0.045f), 0.4f, 0f, null);
            Material clock = TexMat("Mat_Station_Clock", ClockTex(), 1f, 1f, 0.5f);
            Emissive(win, new Color(1.4f, 0.98f, 0.59f), null);
            Emissive(lamp, new Color(2.2f, 1.76f, 1.21f), null);
            Emissive(glass, new Color(0.28f, 0.22f, 0.16f), null);
            Emissive(clock, new Color(0.9f, 0.8f, 0.6f), ClockTex());

            float cx = BridgeX, rail = BridgeDeckY, ytop = rail - 0.2f, pz0 = PortalZ0;
            float zA = 6f, zE = pz0, zB0 = pz0 + 0.3f, zB1 = pz0 + 14f, zBase0 = pz0 + 0.3f;
            float platTop = rail + 0.95f, slabBot = ytop - 1.0f, xIn = 1.75f, xOut = 7.4f;
            float eave = platTop + 3.75f, ridge = eave + 1.6f, rX = 7.7f, rZ0 = zA + 0.8f, rZ1 = zB0;
            float bh = 8.2f, bldTop = ytop + 9.2f, cornTop = bldTop + 0.4f, roofRidge = cornTop + 3.4f, ground = LandY;
            float[] colZ = { 9.5f, 16f, 22.5f, 29f, 35.5f, 42f };
            float[] sides = { -1f, 1f };
            var g = new Multi(); MeshBuilder b = g.mb;

            // Stone: platform bodies, parapets, corbels, the street-level hall, string course, cornice.
            g.Use(stone);
            foreach (float s in sides)
            {
                b.Box(new Vector3(cx + s * (xIn + xOut) * 0.5f, (slabBot + platTop - 0.06f) * 0.5f, (zA + zE) * 0.5f), new Vector3(xOut - xIn, platTop - 0.06f - slabBot, zE - zA));
                b.Box(new Vector3(cx + s * (xOut - 0.125f), platTop + 0.5f, (zA + zB0) * 0.5f), new Vector3(0.25f, 1.0f, zB0 - zA));
                for (float z = zA + 2f; z < zE; z += 4.75f) b.Box(new Vector3(cx + s * 4.6f, slabBot - 0.5f, z), new Vector3(1.6f, 1.0f, 0.7f));
            }
            b.Box(new Vector3(cx, (ground - 0.3f + ytop) * 0.5f, (zBase0 + zB1) * 0.5f), new Vector3(2f * bh, ytop - ground + 0.3f, zB1 - zBase0));
            b.Box(new Vector3(cx, ytop - 0.02f, (zBase0 + zB1) * 0.5f), new Vector3(2f * bh + 0.3f, 0.55f, zB1 - zBase0 + 0.3f));
            b.Box(new Vector3(cx, bldTop + 0.2f, (zB0 + zB1) * 0.5f), new Vector3(2f * bh + 0.7f, 0.4f, zB1 - zB0 + 0.7f));
            // Paving and the platform edge coping.
            g.Use(pave);
            foreach (float s in sides) b.Box(new Vector3(cx + s * (xIn + 0.4f + xOut - 0.25f) * 0.5f, platTop - 0.03f, (zA + zE) * 0.5f), new Vector3(xOut - 0.25f - xIn - 0.4f, 0.06f, zE - zA));
            g.Use(edge);
            foreach (float s in sides) b.Box(new Vector3(cx + s * (xIn + 0.2f), platTop - 0.03f, (zA + zE) * 0.5f), new Vector3(0.4f, 0.1f, zE - zA));
            // Steel: columns, eaves beams, ties.
            g.Use(steel);
            foreach (float s in sides)
            {
                foreach (float z in colZ) b.Box(new Vector3(cx + s * 4.6f, (platTop + eave + 0.5f) * 0.5f, z), new Vector3(0.24f, eave + 0.5f - platTop, 0.24f));
                b.Box(new Vector3(cx + s * 4.6f, eave + 0.3f, (rZ0 + rZ1) * 0.5f), new Vector3(0.22f, 0.6f, rZ1 - rZ0));
            }
            foreach (float z in colZ) b.Box(new Vector3(cx, eave + 0.05f, z), new Vector3(9.2f, 0.16f, 0.16f));
            // The canopy: slate on top, steel underneath, a fascia, and the glazed ridge.
            foreach (float s in sides)
            {
                Vector3 e0 = new Vector3(cx + s * rX, eave, rZ0), r0 = new Vector3(cx, ridge, rZ0), r1 = new Vector3(cx, ridge, rZ1), e1 = new Vector3(cx + s * rX, eave, rZ1);
                Vector3 n = new Vector3(s * (ridge - eave), rX, 0f).normalized, dn = Vector3.down * 0.15f;
                g.Use(slate); b.Quad(b.Vert(e0, n, new Vector2(e0.z, e0.x)), b.Vert(r0, n, new Vector2(r0.z, r0.x)), b.Vert(r1, n, new Vector2(r1.z, r1.x)), b.Vert(e1, n, new Vector2(e1.z, e1.x)));
                g.Use(steel); b.Quad(b.Vert(e0 + dn, -n, Vector2.zero), b.Vert(r0 + dn, -n, Vector2.zero), b.Vert(r1 + dn, -n, Vector2.zero), b.Vert(e1 + dn, -n, Vector2.zero));
                b.Box(new Vector3(e0.x, eave - 0.1f, (rZ0 + rZ1) * 0.5f), new Vector3(0.12f, 0.3f, rZ1 - rZ0));
            }
            g.Use(glass); b.Box(new Vector3(cx, ridge + 0.04f, (rZ0 + rZ1) * 0.5f), new Vector3(1.8f, 0.14f, rZ1 - rZ0));
            // The brick upper storey and its gables.
            g.Use(brick);
            b.Box(new Vector3(cx, (ytop + bldTop) * 0.5f, (zB0 + zB1) * 0.5f), new Vector3(2f * bh, bldTop - ytop, zB1 - zB0));
            foreach (float gz in new[] { zB0, zB1 })
            {
                Vector3 gn = gz < zB1 - 0.1f ? Vector3.back : Vector3.forward;
                b.Tri(b.Vert(new Vector3(cx - bh, cornTop, gz), gn, new Vector2(-bh, cornTop)), b.Vert(new Vector3(cx + bh, cornTop, gz), gn, new Vector2(bh, cornTop)), b.Vert(new Vector3(cx, roofRidge, gz), gn, new Vector2(0f, roofRidge)));
                b.Box(new Vector3(cx, (bldTop + cornTop) * 0.5f, gz), new Vector3(2f * bh, cornTop - bldTop, 0.02f));
            }
            // The building's slate roof, with an underside.
            foreach (float s in sides)
            {
                Vector3 e0 = new Vector3(cx + s * (bh + 0.45f), cornTop - 0.1f, zB0 - 0.35f), r0 = new Vector3(cx, roofRidge + 0.12f, zB0 - 0.35f), r1 = new Vector3(cx, roofRidge + 0.12f, zB1 + 0.35f), e1 = new Vector3(cx + s * (bh + 0.45f), cornTop - 0.1f, zB1 + 0.35f);
                Vector3 n = new Vector3(s * (roofRidge + 0.22f - cornTop), bh + 0.45f, 0f).normalized, dn = Vector3.down * 0.12f;
                g.Use(slate); b.Quad(b.Vert(e0, n, new Vector2(e0.z, e0.x)), b.Vert(r0, n, new Vector2(r0.z, r0.x)), b.Vert(r1, n, new Vector2(r1.z, r1.x)), b.Vert(e1, n, new Vector2(e1.z, e1.x)));
                g.Use(steel); b.Quad(b.Vert(e0 + dn, -n, Vector2.zero), b.Vert(r0 + dn, -n, Vector2.zero), b.Vert(r1 + dn, -n, Vector2.zero), b.Vert(e1 + dn, -n, Vector2.zero));
            }
            // Warm windows on the upper storey and the hall, the glowing street entrance (on the town side).
            g.Use(win);
            foreach (float s in sides) for (int row = 0; row < 2; row++) for (int i = 0; i < 4; i++) b.Box(new Vector3(cx + s * bh, platTop + 2.1f + row * 3.4f, zB0 + 2.0f + i * 3.3f), new Vector3(0.1f, 2.0f, 1.3f));
            for (int row = 0; row < 2; row++) for (int i = 0; i < 4; i++) b.Box(new Vector3(cx - 5.4f + i * 3.6f, platTop + 2.1f + row * 3.4f, zB1), new Vector3(1.3f, 2.0f, 0.1f));
            foreach (float s in sides) for (int row = 0; row < 3; row++) for (int i = 0; i < 4; i++) b.Box(new Vector3(cx + s * bh, ground + 2.6f + row * 3.6f, zBase0 + 2.4f + i * 3.4f), new Vector3(0.1f, 2.0f, 1.4f));
            b.Box(new Vector3(cx, ground + 2.4f, zB1), new Vector3(4.2f, 4.8f, 0.12f));
            foreach (float s in sides) for (int row = 0; row < 2; row++) b.Box(new Vector3(cx + s * 5.3f, ground + 2.6f + row * 4.0f, zB1), new Vector3(1.5f, 2.3f, 0.1f));
            // Lamps: pendants under the canopy, a post at each platform end.
            g.Use(lamp);
            foreach (float s in sides) for (int i = 0; i + 1 < colZ.Length; i++) b.Box(new Vector3(cx + s * 4.6f, eave - 0.95f, (colZ[i] + colZ[i + 1]) * 0.5f), new Vector3(0.42f, 0.28f, 0.42f));
            foreach (float s in sides) b.Box(new Vector3(cx + s * 6.4f, platTop + 3.55f, zA + 0.9f), new Vector3(0.36f, 0.36f, 0.36f));
            g.Use(steel);
            foreach (float s in sides) for (int i = 0; i + 1 < colZ.Length; i++) b.Box(new Vector3(cx + s * 4.6f, eave - 0.4f, (colZ[i] + colZ[i + 1]) * 0.5f), new Vector3(0.04f, 0.85f, 0.04f));
            foreach (float s in sides) b.Box(new Vector3(cx + s * 6.4f, platTop + 1.7f, zA + 0.9f), new Vector3(0.12f, 3.4f, 0.12f));
            // The sign board and the clock on the harbour gable, each in a steel frame.
            float signY = bldTop - 1.15f, clockY = cornTop + 1.35f, zg = zB0 - 0.1f;
            g.Use(board); b.Box(new Vector3(cx, signY, zg + 0.04f), new Vector3(11f, 1.05f, 0.08f));
            g.Use(clock);
            {
                const float r = 1.0f; Vector3 n = Vector3.back;
                b.Quad(b.Vert(new Vector3(cx - r, clockY - r, zg), n, new Vector2(0f, 0f)), b.Vert(new Vector3(cx + r, clockY - r, zg), n, new Vector2(1f, 0f)), b.Vert(new Vector3(cx + r, clockY + r, zg), n, new Vector2(1f, 1f)), b.Vert(new Vector3(cx - r, clockY + r, zg), n, new Vector2(0f, 1f)));
            }
            g.Use(steel);
            {
                float z = zB0 - 0.06f;
                b.Box(new Vector3(cx, signY + 0.6f, z), new Vector3(11.3f, 0.12f, 0.14f)); b.Box(new Vector3(cx, signY - 0.6f, z), new Vector3(11.3f, 0.12f, 0.14f));
                b.Box(new Vector3(cx - 5.6f, signY, z), new Vector3(0.12f, 1.32f, 0.14f)); b.Box(new Vector3(cx + 5.6f, signY, z), new Vector3(0.12f, 1.32f, 0.14f));
                b.Box(new Vector3(cx, clockY + 1.06f, z), new Vector3(2.24f, 0.12f, 0.14f)); b.Box(new Vector3(cx, clockY - 1.06f, z), new Vector3(2.24f, 0.12f, 0.14f));
                b.Box(new Vector3(cx - 1.06f, clockY, z), new Vector3(0.12f, 2.24f, 0.14f)); b.Box(new Vector3(cx + 1.06f, clockY, z), new Vector3(0.12f, 2.24f, 0.14f));
            }
            GameObject go = EmitFar(g, part, "HL_Station");
            if (go != null) go.GetComponent<MeshRenderer>().lightProbeUsage = LightProbeUsage.BlendProbes;

            var sign = new GameObject("HARBORLIGHT CENTRAL");
            sign.transform.SetParent(part, false);
            sign.transform.position = new Vector3(cx, signY, zg - 0.01f);
            var t = sign.AddComponent<TextMeshPro>();
            t.text = "HARBORLIGHT CENTRAL"; t.alignment = TextAlignmentOptions.Center; t.color = new Color(1f, 0.86f, 0.55f);
            t.enableAutoSizing = true; t.fontSizeMin = 0.5f; t.fontSizeMax = 20f; t.characterSpacing = 6f;
            t.rectTransform.sizeDelta = new Vector2(10.4f, 0.8f);
            sign.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            Done(part.gameObject, "Harborlight Central: the elevated station on the viaduct's town end - two platforms under a slate trainshed with " +
                                  "lamps, and the brick station building with its sign and clock. Build the Railway Bridge too: its portal is the " +
                                  "archway at the end of the platforms.");
        }

        /// A station clock face: cream dial, hour marks, black hands at ten past ten, a dark rim.
        static Texture2D ClockTex()
        {
            const int N = 256;
            var px = new Color[N * N];
            Vector2 c = new Vector2(N * 0.5f, N * 0.5f);
            System.Func<Vector2, Vector2, Vector2, float> segDist = (p, a, bb) => { Vector2 ab = bb - a; float tt = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); return (p - (a + ab * tt)).magnitude; };
            float hourA = Mathf.PI * 0.5f - (10f + 10f / 60f) / 12f * Mathf.PI * 2f, minA = Mathf.PI * 0.5f - 10f / 60f * Mathf.PI * 2f;
            Vector2 hEnd = c + new Vector2(Mathf.Cos(hourA), Mathf.Sin(hourA)) * N * 0.24f, mEnd = c + new Vector2(Mathf.Cos(minA), Mathf.Sin(minA)) * N * 0.36f;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f); float r = (p - c).magnitude / (N * 0.5f);
                    Color col = new Color(0.95f, 0.9f, 0.78f);
                    if (r > 0.92f) col = new Color(0.08f, 0.08f, 0.09f);
                    else
                    {
                        float ang = Mathf.Atan2(p.y - c.y, p.x - c.x), step = Mathf.PI * 2f / 12f, d = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, Mathf.Round(ang / step) * step * Mathf.Rad2Deg));
                        if (r > 0.74f && r < 0.86f && d < 2.2f) col = new Color(0.1f, 0.1f, 0.1f);
                        if (segDist(p, c, hEnd) < N * 0.022f || segDist(p, c, mEnd) < N * 0.014f || r < 0.04f) col = new Color(0.06f, 0.06f, 0.06f);
                    }
                    col.a = 1f; px[y * N + x] = col;
                }
            return SaveTex("Tex_Station_Clock", N, N, px, TextureWrapMode.Clamp, false);
        }
    }
}
#endif
