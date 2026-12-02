import { BaseDialog, DialogOptions } from "@serenity-is/corelib";

export interface YouTubePlayerOptions extends DialogOptions {
    videoUrl: string;
    songTitle?: string;
}

export class YouTubePlayerDialog extends BaseDialog<YouTubePlayerOptions> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Default.");

    private iframe?: HTMLIFrameElement;

    protected override renderContents(): any {
        const videoId = YouTubePlayerDialog.extractVideoId(this.options.videoUrl);
        if (!videoId) {
            return (
                <div class="p-3 text-danger">
                    Invalid YouTube URL: {this.options.videoUrl}
                </div>
            );
        }

        const embedUrl = `https://www.youtube.com/embed/${encodeURIComponent(videoId)}?autoplay=1`;
        return (
            <div class="p-2">
                <div style="position: relative; padding-bottom: 56.25%; height: 0; overflow: hidden;">
                    <iframe
                        ref={el => this.iframe = el}
                        src={embedUrl}
                        title={this.options.songTitle || "YouTube Player"}
                        style="position: absolute; top: 0; left: 0; width: 100%; height: 100%; border: 0;"
                        allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                        allowFullscreen
                    />
                </div>
            </div>
        );
    }

    protected override getDialogOptions(): DialogOptions {
        const opt = super.getDialogOptions();
        opt.title = this.options.songTitle ? `Play: ${this.options.songTitle}` : "Play Song";
        opt.modal = true;
        opt.width = 720;
        return opt;
    }

    protected override onDialogClose(result?: any): void {
        if (this.iframe) {
            this.iframe.src = "";
        }
        super.onDialogClose(result);
    }

    public static extractVideoId(url?: string): string | null {
        if (!url) return null;
        const trimmed = url.trim();
        const match = trimmed.match(
            /(?:youtube\.com\/(?:watch\?.*v=|embed\/|shorts\/)|youtu\.be\/)([a-zA-Z0-9_-]{11})/
        );
        return match ? match[1] : null;
    }
}
