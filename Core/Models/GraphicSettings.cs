using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Core.Models
{
    public record GraphicSettings
    {
        public string Resolution { get; init; }
        public bool Fullscreen { get; init; }
        public int TargetFPS { get; init; }
        public GraphicSettings(string resolution, bool fullscreen, int targetFPS)
        {
            Resolution = resolution;
            Fullscreen = fullscreen;
            TargetFPS = targetFPS;
        }

        public override string ToString() => $"Resolution = {Resolution}, Fullscreen = {Fullscreen}, TargetFPS = {TargetFPS}";
    }
}
