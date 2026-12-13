
import { useEffect, useRef, useState } from "react";
import { Link } from "react-router-dom";

import {
    getVideoSource,
    getVideoEmbedUrl
} from "../../utils/videoUrl.js";

import "./MovieCard.css";

//=================== Component Movie Card ========================

function MovieCard({ movie }) {
    const [isPreviewing, setIsPreviewing] = useState(false);

    const videoRef = useRef(null);

    const videoSource = getVideoSource(movie.trailerUrl);

    const hasTrailer = videoSource.type !== "none";

    const isEmbeddedVideo = [
        "youtube",
        "google-drive",
        "vimeo"
    ].includes(videoSource.type);

    const previewUrl = isEmbeddedVideo
        ? getVideoEmbedUrl(videoSource, {
            autoplay: true,
            muted: true,
            controls: false,
            loop: true
        })
        : "";

    //=================== Phát video trực tiếp ========================

    useEffect(() => {
        const video = videoRef.current;

        if (!isPreviewing || isEmbeddedVideo || !video) {
            return;
        }

        video.currentTime = 0;

        video.play().catch(() => {});

        return () => {
            video.pause();
            video.currentTime = 0;
        };
    }, [
        isPreviewing,
        isEmbeddedVideo,
        movie.trailerUrl
    ]);

    //=================== Xử lý Hover ========================

    const handleMouseEnter = () => {
        if (hasTrailer) {
            setIsPreviewing(true);
        }
    };

    const handleMouseLeave = () => {
        setIsPreviewing(false);
    };

    //=================== Hỗ trợ bàn phím ========================

    const handleFocus = () => {
        if (hasTrailer) {
            setIsPreviewing(true);
        }
    };

    const handleBlur = (event) => {
        if (!event.currentTarget.contains(event.relatedTarget)) {
            setIsPreviewing(false);
        }
    };

    return (
        <div
            className={`movie-card ${isPreviewing ? "movie-card--preview" : ""}`}
            onMouseEnter={handleMouseEnter}
            onMouseLeave={handleMouseLeave}
            onFocusCapture={handleFocus}
            onBlurCapture={handleBlur}
        >
            {/*=================== Poster ========================*/}

            <div className="movie-card__poster-wrapper">
                <img
                    src={movie.poster}
                    alt={movie.title}
                    className="movie-card__poster"
                />

                {/*=================== Video Preview ========================*/}

                {isPreviewing && hasTrailer && (
                    <>
                        {isEmbeddedVideo ? (
                            <iframe
                                key={previewUrl}
                                className="movie-card__preview-video"
                                src={previewUrl}
                                title={`Trailer ${movie.title}`}
                                allow="autoplay; encrypted-media; picture-in-picture"
                                referrerPolicy="strict-origin-when-cross-origin"
                            />
                        ) : (
                            <video
                                ref={videoRef}
                                className="movie-card__preview-video"
                                src={videoSource.url}
                                poster={movie.poster}
                                muted
                                loop
                                playsInline
                                autoPlay
                                preload="metadata"
                            />
                        )}
                    </>
                )}

                {/*=================== Preview Label ========================*/}

                {isPreviewing && hasTrailer && (
                    <span className="movie-card__preview-label">
                        PREVIEW
                    </span>
                )}

                {/*=================== Age Rating ========================*/}

                {movie.ageRating && (
                    <span className="movie-card__age">
                        {movie.ageRating}
                    </span>
                )}

                {/*=================== Movie Status ========================*/}

                {movie.status && (
                    <span className="movie-card__status">
                        {movie.status}
                    </span>
                )}
            </div>

            {/*=================== Movie Information ========================*/}

            <div className="movie-card__content">
                <h5 className="movie-card__title">
                    {movie.title}
                </h5>

                <p className="movie-card__genres">
                    {movie.genres?.join(" • ")}
                </p>

                <div className="movie-card__info">
                    <span>
                        <i className="bi bi-clock"></i>
                        {" "}{movie.duration} phút
                    </span>

                    {movie.rating && (
                        <span>
                            <i className="bi bi-star-fill"></i>
                            {" "}{movie.rating}
                        </span>
                    )}
                </div>

                {/*=================== Detail Button ========================*/}

                <Link
                    to={`/movies/${movie.id}`}
                    className="movie-card__button"
                >
                    Xem chi tiết
                </Link>
            </div>
        </div>
    );
}

export default MovieCard;
