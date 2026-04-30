using Core.Bases;
using Core.Features.Community.Posts.Commands.Models;
using MediatR;
using Service.Abstracts;
using Service.AuthServices.Interfaces;

namespace Core.Features.Community.Posts.Commands.Handlers
{
    public class PostCommandHandler :
        IRequestHandler<CreatePostCommand, Response<string>>,
        IRequestHandler<DeletePostCommand, Response<string>>,
        IRequestHandler<ModeratePostCommand, Response<string>>
    {
        private readonly ICommunityPostService _postService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ResponseHandler _responseHandler;

        public PostCommandHandler(
            ICommunityPostService postService,
            ICurrentUserService currentUserService,
            ResponseHandler responseHandler)
        {
            _postService = postService;
            _currentUserService = currentUserService;
            _responseHandler = responseHandler;
        }

        public async Task<Response<string>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _currentUserService.GetUserId();
                await _postService.CreateAsync(request.Content, request.PhotoUrl, userId);
                return _responseHandler.Created<string>("تم إرسال البوست للمراجعة");
            }
            catch (InvalidOperationException ex)
            {
                return _responseHandler.BadRequest<string>(ex.Message);
            }
        }

        public async Task<Response<string>> Handle(DeletePostCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _currentUserService.GetUserId();
                await _postService.DeleteAsync(request.Id, userId);
                return _responseHandler.Deleted<string>("تم الحذف بنجاح");
            }
            catch (UnauthorizedAccessException)
            {
                return _responseHandler.Unauthorized<string>();
            }
        }

        public async Task<Response<string>> Handle(ModeratePostCommand request, CancellationToken cancellationToken)
        {
            var moderatorId = _currentUserService.GetUserId();
            await _postService.ModerateAsync(request.Id, request.Status, request.Note, moderatorId);
            return _responseHandler.Success<string>("تم الاعتماد بنجاح");
        }
    }
}
