// §721 The page a browser sign-in ends on: Karpo's mark, a tick or a mark of warning, and two lines.

using System.Net;

namespace Karpo.Accounts;

/// <summary>
/// §721 The page the browser is left showing once a sign-in comes back to the loopback: Karpo's mark with a
/// tick (signed in) or a mark of warning (not completed) on it, Karpo's name, a heading and a line. One
/// file, no script, nothing fetched: the mark is inline SVG and the styles are in the page. It follows
/// the browser's light or dark scheme, and runs right to left in a language that does.
/// </summary>
public static class SignInPage
{
    /// <summary>The whole page.</summary>
    /// <param name="language">The BCP 47 tag of the language the words are in.</param>
    /// <param name="rightToLeft">Whether that language runs right to left.</param>
    /// <param name="heading">What happened, as plain text.</param>
    /// <param name="text">What to do next, as plain text.</param>
    /// <param name="signedIn">True for a tick on the mark, false for a mark of warning.</param>
    public static string Html(string language, bool rightToLeft, string heading, string text, bool signedIn)
    {
        var lang = WebUtility.HtmlEncode(language);
        var dir = rightToLeft ? "rtl" : "ltr";
        var state = signedIn ? "ok" : "failed";
        var badge = signedIn ? Tick : Warning;
        heading = WebUtility.HtmlEncode(heading);
        text = WebUtility.HtmlEncode(text);
        var logo = Logo;
        return $$$"""
            <!doctype html>
            <html lang="{{{lang}}}" dir="{{{dir}}}"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="color-scheme" content="light dark"><title>Karpo</title><style>
            :root{--brand:#08827d;--brand-ink:#07756f;--ink:#1b1b1f;--muted:#5f5f69;--page:#f4f4f2;--card:#fff;--line:rgba(0,0,0,.08);--ok:#0f7b0f;--bad:#c42b1c}
            @media (prefers-color-scheme:dark){:root{--brand:#2cc7c0;--brand-ink:#45d3cc;--ink:#f3f3f5;--muted:#a9a9b4;--page:#151517;--card:#222226;--line:rgba(255,255,255,.09);--ok:#6ccb5f;--bad:#ff99a4}}
            *{box-sizing:border-box}
            html,body{min-height:100%;margin:0}
            body{min-height:100vh;display:grid;place-items:center;padding:24px;color:var(--ink);background:radial-gradient(900px 520px at 50% -8%,color-mix(in srgb,var(--brand) 20%,transparent),transparent 72%),var(--page);font:15px/1.55 "Segoe UI Variable Text","Segoe UI",system-ui,sans-serif}
            main{width:100%;max-width:420px;padding:44px 36px 34px;text-align:center;background:var(--card);border:1px solid var(--line);border-radius:20px;box-shadow:0 1px 2px rgba(0,0,0,.04),0 16px 48px rgba(0,0,0,.10);animation:rise .4s cubic-bezier(.2,.8,.2,1)}
            .mark{position:relative;width:76px;height:76px;margin:0 auto 22px}
            .logo{display:block;width:76px;height:76px;border-radius:18px;overflow:hidden;box-shadow:0 8px 22px color-mix(in srgb,var(--brand) 38%,transparent)}
            .badge{position:absolute;inset-inline-end:-9px;bottom:-9px;display:grid;place-items:center;width:32px;height:32px;border-radius:50%;background:var(--ok);border:3px solid var(--card);animation:pop .45s .15s cubic-bezier(.3,1.5,.5,1) both}
            .failed .badge{background:var(--bad)}
            .badge svg{width:15px;height:15px}
            .app{margin:0 0 6px;font-size:13px;font-weight:600;letter-spacing:.06em;text-transform:uppercase;color:var(--brand-ink)}
            h1{margin:0 0 10px;font:600 23px/1.3 "Segoe UI Variable Display","Segoe UI",system-ui,sans-serif}
            p{margin:0;color:var(--muted)}
            @keyframes rise{from{opacity:0;transform:translateY(10px)}}
            @keyframes pop{from{opacity:0;transform:scale(.4)}}
            @media (prefers-reduced-motion:reduce){main,.badge{animation:none}}
            </style></head>
            <body><main class="{{{state}}}"><div class="mark">{{{logo}}}<span class="badge">{{{badge}}}</span></div><div class="app">Karpo</div><h1>{{{heading}}}</h1><p>{{{text}}}</p></main></body></html>
            """;
    }

    private const string Tick = """<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M3.2 8.6l3.1 3.1 6.5-7.2" fill="none" stroke="var(--card)" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"/></svg>""";

    private const string Warning = """<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 3.2v5.6" fill="none" stroke="var(--card)" stroke-width="2.4" stroke-linecap="round"/><circle cx="8" cy="12.4" r="1.4" fill="var(--card)"/></svg>""";

    private const string Logo = """
        <svg class="logo" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1024 1024">
        <defs>
        <linearGradient id="k0" gradientUnits="userSpaceOnUse" x1="310" y1="980" x2="30" y2="1260"><stop offset="0" stop-color="#00585E" stop-opacity="0"/><stop offset="1" stop-color="#00585E" stop-opacity=".3"/></linearGradient><linearGradient id="k1" gradientUnits="userSpaceOnUse" x1="590" y1="700" x2="310" y2="980"><stop offset="0" stop-color="#00585E" stop-opacity="0"/><stop offset="1" stop-color="#00585E" stop-opacity=".3"/></linearGradient><linearGradient id="k2" gradientUnits="userSpaceOnUse" x1="870" y1="420" x2="590" y2="700"><stop offset="0" stop-color="#00585E" stop-opacity="0"/><stop offset="1" stop-color="#00585E" stop-opacity=".3"/></linearGradient><linearGradient id="k3" gradientUnits="userSpaceOnUse" x1="1150" y1="140" x2="870" y2="420"><stop offset="0" stop-color="#00585E" stop-opacity="0"/><stop offset="1" stop-color="#00585E" stop-opacity=".3"/></linearGradient><linearGradient id="k4" gradientUnits="userSpaceOnUse" x1="1430" y1="-140" x2="1150" y2="140"><stop offset="0" stop-color="#00585E" stop-opacity="0"/><stop offset="1" stop-color="#00585E" stop-opacity=".3"/></linearGradient>
        <clipPath id="kp"><rect width="1024" height="1024" rx="16"/></clipPath>
        </defs>
        <rect width="1024" height="1024" rx="16" fill="#0AA39E"/>
        <g clip-path="url(#kp)">
        <path d="M-560-50V890A560 370 0 0 0 0 1260H60a520 480 0 0 1 520 480v-640h520V-50ZM-280-50V610a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v-360h240V-50Z" fill="url(#k0)" fill-rule="evenodd"/>
        <path d="M-280-50V610a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v-360h240V-50ZM0-50V330a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v-80h-40V-50Z" fill="url(#k1)" fill-rule="evenodd"/>
        <path d="M0-50V330a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v-80h-40V-50ZM280-50V50a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v200h-320V-50Z" fill="url(#k2)" fill-rule="evenodd"/>
        <path d="M280-50V50a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v200h-320V-50ZM560-50v-180a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v480h-500V-50Z" fill="url(#k3)" fill-rule="evenodd"/>
        <path d="M560-50v-180a560 370 0 0 0 560 370h60a520 480 0 0 1 520 480v480h-500V-50Z" fill="url(#k4)" fill-rule="evenodd"/>
        </g>
        <rect x="144" y="272" width="224" height="224" rx="16" fill="#fff"/><rect x="400" y="272" width="224" height="224" rx="16" fill="#fff"/><rect x="656" y="272" width="224" height="224" rx="16" fill="rgba(255, 255, 255, 0.42)"/><rect x="144" y="544" width="736" height="208" rx="16" fill="#fff"/><linearGradient id="kag" gradientUnits="userSpaceOnUse" x1="0" y1="606.4" x2="0" y2="752"><stop offset="0" stop-color="#fff"/><stop offset="1" stop-color="#C6ECEA"/></linearGradient>
        <clipPath id="kac"><rect x="144" y="544" width="736" height="208" rx="16"/></clipPath>
        <path d="M144 600 A 420 152 0 0 0 564 752 H144Z" fill="url(#kag)" clip-path="url(#kac)"/>
        </svg>
        """;
}
