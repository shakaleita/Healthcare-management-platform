namespace DS9.Domain;
public enum TaskState { Pending,Assigned,Completed,Cancelled }
public sealed class CareTask(string description) {
 public string Description{get;}=string.IsNullOrWhiteSpace(description)?throw new ArgumentException("Description required"):description.Trim();
 public TaskState State{get;private set;}=TaskState.Pending;
 public Guid? Assignee{get;private set;}
 public void Assign(Guid staff){if(State!=TaskState.Pending||staff==Guid.Empty)throw new InvalidOperationException("Cannot assign");Assignee=staff;State=TaskState.Assigned;}
 public void Complete(Guid staff){if(State!=TaskState.Assigned||Assignee!=staff)throw new InvalidOperationException("Assignee required");State=TaskState.Completed;}
 public void Cancel(){if(State is TaskState.Completed or TaskState.Cancelled)throw new InvalidOperationException("Terminal task");State=TaskState.Cancelled;}
}
