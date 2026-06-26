using System.Collections;
using UnityEngine;

public class HopperCrossfadeController : MonoBehaviour
{
    [Header("Hopper Models")]
    public GameObject fullHopper;
    public GameObject cutawayHopper;

    [Header("Fade Settings")]
    public float fadeDuration = 1.0f;
    public bool startWithFullHopper = true;
    public bool disableInvisibleAfterFade = true;

    [Header("Alpha Settings")]
    [Range(0f, 1f)] public float visibleAlpha = 1.0f;
    [Range(0f, 1f)] public float hiddenAlpha = 0.0f;

    [Header("Smoothing")]
    public bool useSmoothStep = true;

    private Material[] fullMaterials;
    private Material[] cutawayMaterials;

    private bool showingCutaway;
    private Coroutine fadeRoutine;

    private void Start()
    {
        if (fullHopper == null || cutawayHopper == null)
        {
            Debug.LogWarning("Assign Full Hopper and Cutaway Hopper.");
            return;
        }

        fullMaterials = CollectMaterials(fullHopper);
        cutawayMaterials = CollectMaterials(cutawayHopper);

        showingCutaway = !startWithFullHopper;

        if (startWithFullHopper)
        {
            fullHopper.SetActive(true);
            cutawayHopper.SetActive(false);

            SetOpaque(fullMaterials);
            SetAlpha(fullMaterials, visibleAlpha);

            SetTransparent(cutawayMaterials);
            SetAlpha(cutawayMaterials, hiddenAlpha);
        }
        else
        {
            fullHopper.SetActive(false);
            cutawayHopper.SetActive(true);

            SetOpaque(cutawayMaterials);
            SetAlpha(cutawayMaterials, visibleAlpha);

            SetTransparent(fullMaterials);
            SetAlpha(fullMaterials, hiddenAlpha);
        }
    }

    public void ToggleHopperView()
    {
        SetCutawayView(!showingCutaway);
    }

    public void ShowCutaway()
    {
        SetCutawayView(true);
    }

    public void ShowFull()
    {
        SetCutawayView(false);
    }

    public void SetCutawayView(bool showCutaway)
    {
        if (showCutaway == showingCutaway)
            return;

        showingCutaway = showCutaway;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(CrossfadeRoutine(showCutaway));
    }

    private IEnumerator CrossfadeRoutine(bool showCutaway)
    {
        fullHopper.SetActive(true);
        cutawayHopper.SetActive(true);

        // During transition, both must be transparent so alpha can animate.
        SetTransparent(fullMaterials);
        SetTransparent(cutawayMaterials);

        float fullFrom = GetAlpha(fullMaterials, showCutaway ? visibleAlpha : hiddenAlpha);
        float cutawayFrom = GetAlpha(cutawayMaterials, showCutaway ? hiddenAlpha : visibleAlpha);

        float fullTo = showCutaway ? hiddenAlpha : visibleAlpha;
        float cutawayTo = showCutaway ? visibleAlpha : hiddenAlpha;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / fadeDuration);

            if (useSmoothStep)
                t = Mathf.SmoothStep(0f, 1f, t);

            float fullAlpha = Mathf.Lerp(fullFrom, fullTo, t);
            float cutawayAlpha = Mathf.Lerp(cutawayFrom, cutawayTo, t);

            SetAlpha(fullMaterials, fullAlpha);
            SetAlpha(cutawayMaterials, cutawayAlpha);

            yield return null;
        }

        SetAlpha(fullMaterials, fullTo);
        SetAlpha(cutawayMaterials, cutawayTo);

        if (showCutaway)
        {
            // Final state: cutaway is fully visible and opaque again.
            SetAlpha(cutawayMaterials, visibleAlpha);
            SetOpaque(cutawayMaterials);

            if (disableInvisibleAfterFade)
            {
                SetAlpha(fullMaterials, hiddenAlpha);
                fullHopper.SetActive(false);
            }
        }
        else
        {
            // Final state: full hopper is fully visible and opaque again.
            SetAlpha(fullMaterials, visibleAlpha);
            SetOpaque(fullMaterials);

            if (disableInvisibleAfterFade)
            {
                SetAlpha(cutawayMaterials, hiddenAlpha);
                cutawayHopper.SetActive(false);
            }
        }

        fadeRoutine = null;
    }

    private Material[] CollectMaterials(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);

        int materialCount = 0;

        foreach (Renderer r in renderers)
        {
            materialCount += r.materials.Length;
        }

        Material[] result = new Material[materialCount];

        int index = 0;

        foreach (Renderer r in renderers)
        {
            Material[] mats = r.materials;

            for (int i = 0; i < mats.Length; i++)
            {
                result[index] = mats[i];
                index++;
            }
        }

        return result;
    }

    private void SetAlpha(Material[] materials, float alpha)
    {
        if (materials == null)
            return;

        foreach (Material mat in materials)
        {
            if (mat == null)
                continue;

            if (mat.HasProperty("_Color"))
            {
                Color c = mat.GetColor("_Color");
                c.a = alpha;
                mat.SetColor("_Color", c);
            }

            if (mat.HasProperty("_BaseColor"))
            {
                Color c = mat.GetColor("_BaseColor");
                c.a = alpha;
                mat.SetColor("_BaseColor", c);
            }
        }
    }

    private float GetAlpha(Material[] materials, float fallback)
    {
        if (materials == null || materials.Length == 0)
            return fallback;

        foreach (Material mat in materials)
        {
            if (mat == null)
                continue;

            if (mat.HasProperty("_BaseColor"))
                return mat.GetColor("_BaseColor").a;

            if (mat.HasProperty("_Color"))
                return mat.GetColor("_Color").a;
        }

        return fallback;
    }

    private void SetTransparent(Material[] materials)
    {
        if (materials == null)
            return;

        foreach (Material mat in materials)
        {
            if (mat == null)
                continue;

            // Built-in Standard shader
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 3f); // Transparent
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);

                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

                mat.renderQueue = 3000;
            }

            // URP Lit shader
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f); // Transparent
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);

                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

                mat.renderQueue = 3000;
            }
        }
    }

    private void SetOpaque(Material[] materials)
    {
        if (materials == null)
            return;

        foreach (Material mat in materials)
        {
            if (mat == null)
                continue;

            // Built-in Standard shader
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 0f); // Opaque
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);

                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

                mat.renderQueue = -1;
            }

            // URP Lit shader
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 0f); // Opaque
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);

                mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");

                mat.renderQueue = -1;
            }
        }
    }
}