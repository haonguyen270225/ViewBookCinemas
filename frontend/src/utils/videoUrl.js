
// =====================================================
// VIDEO URL UTILS
// Hỗ trợ YouTube, Google Drive và video trực tiếp
// =====================================================

export const getVideoSource = (url) => {
    if (!url || typeof url !== "string") {
        return {
            type: "none",
            url: ""
        };
    }

    const value = url.trim();

    try {
        const parsedUrl = new URL(value);
        const hostname = parsedUrl.hostname.replace(/^www\./, "");

        // YouTube
        if (
            hostname === "youtube.com" ||
            hostname === "m.youtube.com" ||
            hostname === "youtube-nocookie.com"
        ) {
            let videoId = "";

            if (parsedUrl.pathname === "/watch") {
                videoId = parsedUrl.searchParams.get("v") || "";
            } else {
                const match = parsedUrl.pathname.match(
                    /\/(?:embed|shorts|live)\/([^/?]+)/
                );

                videoId = match?.[1] || "";
            }

            if (videoId) {
                return {
                    type: "youtube",
                    url: `https://www.youtube.com/embed/${videoId}`
                };
            }
        }

        if (hostname === "youtu.be") {
            const videoId = parsedUrl.pathname.split("/").filter(Boolean)[0];

            if (videoId) {
                return {
                    type: "youtube",
                    url: `https://www.youtube.com/embed/${videoId}`
                };
            }
        }

        // Google Drive
        if (
            hostname === "drive.google.com" ||
            hostname === "docs.google.com"
        ) {
            const fileId =
                parsedUrl.pathname.match(/\/file\/d\/([^/]+)/)?.[1] ||
                parsedUrl.searchParams.get("id");

            if (fileId) {
                return {
                    type: "google-drive",
                    url: `https://drive.google.com/file/d/${fileId}/preview`
                };
            }
        }

        // Vimeo
        if (hostname === "vimeo.com") {
            const videoId = parsedUrl.pathname
                .split("/")
                .filter(Boolean)
                .pop();

            if (videoId && /^\d+$/.test(videoId)) {
                return {
                    type: "vimeo",
                    url: `https://player.vimeo.com/video/${videoId}`
                };
            }
        }

        // Video trực tiếp
        return {
            type: "direct",
            url: value
        };
    } catch {
        // Hỗ trợ đường dẫn video nội bộ như /trailers/movie.mp4
        return {
            type: "direct",
            url: value
        };
    }
};

// Tạo URL nhúng có hỗ trợ autoplay
export const getVideoEmbedUrl = (
    source,
    {
        autoplay = false,
        muted = false,
        controls = true,
        loop = false
    } = {}
) => {
    if (!source?.url) return "";

    const url = new URL(source.url);

    if (source.type === "youtube") {
        url.searchParams.set("autoplay", autoplay ? "1" : "0");
        url.searchParams.set("mute", muted ? "1" : "0");
        url.searchParams.set("controls", controls ? "1" : "0");
        url.searchParams.set("playsinline", "1");
        url.searchParams.set("rel", "0");

        if (loop) {
            const videoId = url.pathname.split("/").pop();

            url.searchParams.set("loop", "1");
            url.searchParams.set("playlist", videoId);
        }
    }

    if (source.type === "google-drive") {
        url.searchParams.set("autoplay", autoplay ? "1" : "0");
    }

    if (source.type === "vimeo") {
        url.searchParams.set("autoplay", autoplay ? "1" : "0");
        url.searchParams.set("muted", muted ? "1" : "0");
        url.searchParams.set("controls", controls ? "1" : "0");
    }

    return url.toString();
};
