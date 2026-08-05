Req | Summary | acceptance | testcase | status
1 | only availabl book| 1 |ReserveBook_AvailableBookAndValidMember_
ReturnsSuccess; 
ReserveBook_AvailableBook_MarksBookAsRes
erved  | Passed
2 | reject empty id| 2 | Member_EmptyMemberId_ThrowsException | Passed
3 | reject already reserved| 3 | ReserveBook_AlreadyReservedBook_ReturnsFa
ilure | Passed
4 | return clear successof falure message| 4 | ReserveBook_NullBook_ReturnsClearFailureMe
ssage; 
ReserveBook_NullMember_ReturnsClearFailur
eMessage | Passed

Traceability helps the team check whether each requirement has test evidence. It also 
supports change management because if a requirement changes, the related test cases can 
be identified, reviewed, and updated.