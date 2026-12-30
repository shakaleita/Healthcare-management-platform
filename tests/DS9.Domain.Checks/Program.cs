using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var t=new CareTask("Prepare room");var staff=Guid.NewGuid();Reject(()=>t.Complete(staff));t.Assign(staff);Reject(()=>t.Assign(Guid.NewGuid()));Reject(()=>t.Complete(Guid.NewGuid()));t.Complete(staff);Check(t.State==TaskState.Completed);Reject(t.Cancel);var p=new CareTask("Review checklist");p.Cancel();Reject(()=>p.Assign(staff));
Console.WriteLine($"PASS: {passed} domain assertions");
