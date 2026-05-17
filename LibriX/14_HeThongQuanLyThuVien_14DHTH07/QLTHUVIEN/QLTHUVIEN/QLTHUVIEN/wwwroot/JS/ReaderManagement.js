//Thêm thông tin
function showFormAdd() {
    document.getElementById("info").style.display = "none";
    document.getElementById("update").style.display = "none";
  document.getElementById("add").style.display = "block";
}
function closeFormAdd() {
  document.getElementById("add").style.display = "none";
}

//Cập nhật thông tin
function showFormUpdate() {
    document.getElementById("update").style.display = "block";
    document.getElementById("add").style.display = "none";
    document.getElementById("info").style.display = "none";
}
function closeFormupdate() {
    document.getElementById("update").style.display = "none";
}
//Thông tin
function showFormInfo() {
    document.getElementById("update").style.display = "none";
    document.getElementById("add").style.display = "none";
    document.getElementById("info").style.display = "block";
}
function closeFormInfo() {
    document.getElementById("info").style.display = "none";
}

//function NoticeDelete() {
//  alert("Xóa thành công");
//}
//function Information() {
//  document.getElementById("add").style.display = "block";
//  document.getElementById("title").innerText = "Thông tin độc giả";
//}
