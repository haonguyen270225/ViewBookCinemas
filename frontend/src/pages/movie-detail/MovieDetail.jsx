
import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";

import { getMovieById } from "../../services/movieService.js";

import {
    getVideoSource,
    getVideoEmbedUrl
} from "../../utils/videoUrl.js";

import MovieReviews from "../../components/movie/MovieReviews/MovieReviews.jsx";

import Navbar from "../../components/layout/Navbar.jsx";
import Footer from "../../components/layout/Footer.jsx";

import "./MovieDetail.css";

//=================== Trang chi tiết phim ========================

function MovieDetail() {
    const { id } = useParams();

    const [movie, setMovie] = useState(null);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");
    const [reloadTrigger, setReloadTrigger] = useState(0);

    //=================== Lấy thông tin phim ========================

    useEffect(() => {
        let isMounted = true;

        const fetchMovie = async () => {
            try {
                setIsLoading(true);
                setError("");

                const movieData = await getMovieById(id);

                if (isMounted) {
                    setMovie(movieData);
                }
            } catch (error) {
                console.error("Không thể tải thông tin phim:", error);

                if (isMounted) {
                    setError(
                        error.message ||
                        "Không thể tải thông tin phim. Vui lòng thử lại."
                    );
                }
            } finally {
                if (isMounted) {
                    setIsLoading(false);
                }
            }
        };

        fetchMovie();

        return () => {
            isMounted = false;
        };
    }, [id, reloadTrigger]);

    //=================== Trạng thái đang tải ========================

    if (isLoading) {
        return (
            <>
                <Navbar />

                <main className="movie-detail-not-found">
                    <div className="spinner-border text-primary" role="status">
                        <span className="visually-hidden">Loading...</span>
                    </div>

                    <p>Đang tải thông tin phim...</p>
                </main>

                <Footer />
            </>
        );
    }

    //=================== Trạng thái lỗi ========================

    if (error) {
        return (
            <>
                <Navbar />

                <main className="movie-detail-not-found">
                    <h2>Không thể tải thông tin phim!</h2>

                    <p>{error}</p>

                    <button
                        type="button"
                        className="btn-back-movies"
                        onClick={() => setReloadTrigger((prev) => prev + 1)}
                    >
                        Thử lại
                    </button>

                    <Link to="/movies" className="btn-back-movies">
                        Quay lại danh sách phim
                    </Link>
                </main>

                <Footer />
            </>
        );
    }

    //=================== Kiểm tra phim ========================

    if (!movie) {
        return (
            <>
                <Navbar />

                <main className="movie-detail-not-found">
                    <h2>Không tìm thấy phim!</h2>

                    <p>Phim bạn đang tìm kiếm không tồn tại.</p>

                    <Link to="/movies" className="btn-back-movies">
                        Quay lại danh sách phim
                    </Link>
                </main>

                <Footer />
            </>
        );
    }

    const videoSource = getVideoSource(movie.trailerUrl);

    const isEmbeddedVideo = [
        "youtube",
        "google-drive",
        "vimeo"
    ].includes(videoSource.type);

    const embeddedUrl = isEmbeddedVideo
        ? getVideoEmbedUrl(videoSource, {
            autoplay: false,
            muted: false,
            controls: true
        })
        : "";

    //=================== Hiển thị chi tiết phim ========================

    return (
        <>
            <Navbar />

            <main className="movie-detail-page">
                <div className="movie-detail-container">

                    {/*=================== Nút quay lại ========================*/}

                    <Link to="/movies" className="movie-detail-back">
                        <span className="movie-detail-back-arrow">←</span>
                        <span>Quay lại danh sách phim</span>
                    </Link>

                    {/*=================== Thông tin phim ========================*/}

                    <div className="movie-detail-content">

                        <div className="movie-detail-poster">
                            <img src={movie.poster} alt={movie.title} />
                        </div>

                        <div className="movie-detail-info">
                            <span className="movie-detail-status">
                                {movie.status}
                            </span>

                            <h1>{movie.title}</h1>

                            <div className="movie-detail-meta">
                                {movie.ageRating && (
                                    <span>{movie.ageRating}</span>
                                )}

                                {movie.duration && (
                                    <span>{movie.duration} phút</span>
                                )}

                                {movie.rating != null && (
                                    <span className="movie-detail-rating">
                                        <span className="movie-detail-star">★</span>
                                        {movie.rating}/10
                                    </span>
                                )}
                            </div>

                            {Array.isArray(movie.genres) && movie.genres.length > 0 && (
                                <div className="movie-detail-genres">
                                    {movie.genres.map((genre, index) => (
                                        <span key={index}>{genre}</span>
                                    ))}
                                </div>
                            )}

                            <div className="movie-detail-description">
                                <h3>Nội dung phim</h3>

                                <p>
                                    {movie.description ||
                                        "Thông tin nội dung phim đang được cập nhật."}
                                </p>
                            </div>

                            <Link
                                to="/showtimes"
                                className="movie-detail-booking"
                            >
                                Đặt vé ngay
                            </Link>
                        </div>
                    </div>

                    {/*=================== Trailer phim ========================*/}

                    {videoSource.type !== "none" && (
                        <div className="movie-detail-trailer">
                            <h2>Trailer phim</h2>

                            <div className="movie-detail-trailer-player">
                                {isEmbeddedVideo ? (
                                    <iframe
                                        src={embeddedUrl}
                                        title={`Trailer ${movie.title}`}
                                        allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
                                        allowFullScreen
                                        referrerPolicy="strict-origin-when-cross-origin"
                                    />
                                ) : (
                                    <video
                                        src={videoSource.url}
                                        controls
                                        playsInline
                                        preload="metadata"
                                    />
                                )}
                            </div>
                        </div>
                    )}
                </div>

                {/*=================== Movie Reviews ========================*/}

                <section className="movie-detail-reviews-section">
                    <div className="container">
                        <MovieReviews movieId={movie.id} />
                    </div>
                </section>
            </main>

            <Footer />
        </>
    );
}

export default MovieDetail;
