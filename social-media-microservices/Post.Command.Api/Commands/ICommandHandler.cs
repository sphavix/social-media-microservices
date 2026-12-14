namespace Post.Command.Api.Commands
{
    public interface ICommandHandler
    {
        Task HandleAsync(CreatePostCommand command);
        Task HandleAsync(AddCommentCommand command);
        Task HandleAsync(DeletePostCommand command);
        Task HandleAsync(LikePostCommand command);
        Task HandleAsync(RemoveCommentCommand command);
        Task HandleAsync(UpdateCommentCommand command);
        Task HandleAsync(UpdatePostCommand command);
    }
}
