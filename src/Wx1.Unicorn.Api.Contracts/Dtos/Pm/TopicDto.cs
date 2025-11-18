using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class TopicDto : IDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
}
