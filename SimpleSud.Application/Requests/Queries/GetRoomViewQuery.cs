using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Queries;

public sealed record GetRoomViewQuery(string SessionId) : IRequest<RoomView>;

