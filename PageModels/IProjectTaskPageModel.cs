using CommunityToolkit.Mvvm.Input;
using ProjetoSobre.Models;

namespace ProjetoSobre.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}