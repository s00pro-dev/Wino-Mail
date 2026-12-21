using System;
using System.Threading.Tasks;

namespace s00pro.Core.Domain.Interfaces;

public interface IDispatcher
{
    Task ExecuteOnUIThread(Action action);
}
