using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace homework.application.Entities;

public class Choice
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public Guid HomeWorkId { get; set; }
    public virtual HomeWork HomeWork { get; set; }

    public Choice()
    {
        Id = Guid.NewGuid();
    }

    public static Choice Create(string name, int sequence, Guid homeWorkId)
    {
        return new Choice
        {
            Name = name,
            Sequence = sequence,
            HomeWorkId = homeWorkId
        };
    }

    public void Update(string name, int sequence)
    {
        Name = name;
        Sequence = sequence;
    }
}