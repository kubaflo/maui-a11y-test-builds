using CommunityToolkit.Mvvm.Input;
using A11yApp.Models;

namespace A11yApp.PageModels;

public interface IProjectTaskPageModel
{
	IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
	bool IsBusy { get; }
}