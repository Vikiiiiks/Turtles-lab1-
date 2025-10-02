using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turtles
{
    public interface ICanTeach
    {
        void Teach(MutatedAnimal student, string skill);
    }

    public interface ICanInteractWithTeam
    {
        void ApplyTeamInteraction(MutatedAnimal target, string command);
    }

    public interface ICanMeditate
    {
        void Meditate();
    }
}
