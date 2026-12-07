using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Application.Features.MediatorDesingPattern.Commands.CastCommands
{
    public class UpdateCastCommand:IRequest
    {//update tamamını kullanır çünkü tamam güncellenir
        public int CastId { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? Overwill { get; set; }
        public string? Biography { get; set; }
    }
}
