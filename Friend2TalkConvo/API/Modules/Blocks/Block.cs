using System;
namespace Friend2TalkConvo.API.Modules.Blocks;

public class Block
{
    public Guid BlockerId { get; set; }
    public Guid BlockedId { get; set; }
    public DateTime CreatedAt { get;set; }   
}