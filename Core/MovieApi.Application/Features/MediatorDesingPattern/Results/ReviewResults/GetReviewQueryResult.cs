namespace MovieApi.Application.Features.MediatorDesingPattern.Results.ReviewResults
{
    public class GetReviewQueryResult
    {
        public int ReviewId { get; set; }
        public string ReviewCommenet { get; set; }
        public byte UserRating { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool Status { get; set; }
        public string UserId { get; set; }
        public int MovieId { get; set; }
        public bool IsSpoiler { get; set; }
        public int LikeCount { get; set; }
        public decimal? SentimentScore { get; set; }
    }
}
