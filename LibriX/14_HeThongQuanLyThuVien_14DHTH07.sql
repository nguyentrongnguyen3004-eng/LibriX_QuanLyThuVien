CREATE DATABASE LibriXDb;
GO
USE LibriXDb;
GO

/* =====================================================
   USERS
===================================================== */
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Role NVARCHAR(20) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255),
    Avatar NVARCHAR(255),
    Status NVARCHAR(20) NOT NULL,

    Name NVARCHAR(255) NOT NULL,
    Dob DATE,
    Gender NVARCHAR(10),
    NationalId NVARCHAR(50),
    Phone NVARCHAR(20),
    Address NVARCHAR(255),

    JoinDate DATE,
    CardExpiry DATE,
    CardType NVARCHAR(50),

    MaxBorrows INT,
    MaxDays INT
);

/* =====================================================
   BOOKS
===================================================== */
CREATE TABLE Books (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    Author NVARCHAR(255),
    Category NVARCHAR(100),
    Price DECIMAL(18,2),
    BorrowStock INT,
    SaleStock INT,
    CoverUrl NVARCHAR(255),
    Description NVARCHAR(MAX),
    Rating FLOAT,
    TotalReviews INT
);

/* =====================================================
   TRANSACTIONS
===================================================== */
CREATE TABLE Transactions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    UserName NVARCHAR(255),
    TotalAmount DECIMAL(18,2),
    Date DATETIME,
    Status NVARCHAR(50),

    CONSTRAINT FK_Transactions_Users
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

/* =====================================================
   TRANSACTION ITEMS
===================================================== */
CREATE TABLE TransactionItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TransactionId INT NOT NULL,
    BookId INT NOT NULL,
    Quantity INT,
    Type NVARCHAR(20),

    IsReturned BIT,
    IsLost BIT,
    DueDate DATE,
    ReturnDate DATE,
    FineAmount DECIMAL(18,2),

    OrderStatus NVARCHAR(50),

    CONSTRAINT FK_TransactionItems_Transactions
    FOREIGN KEY (TransactionId) REFERENCES Transactions(Id),

    CONSTRAINT FK_TransactionItems_Books
    FOREIGN KEY (BookId) REFERENCES Books(Id)
);

/* =====================================================
   REVIEWS
===================================================== */
CREATE TABLE Reviews (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT,
    UserId INT,
    UserName NVARCHAR(255),
    UserAvatar NVARCHAR(255),
    Rating INT,
    Comment NVARCHAR(MAX),
    Date DATETIME,

    CONSTRAINT FK_Reviews_Books
    FOREIGN KEY (BookId) REFERENCES Books(Id),

    CONSTRAINT FK_Reviews_Users
    FOREIGN KEY (UserId) REFERENCES Users(Id),

    CONSTRAINT UQ_Review UNIQUE (BookId, UserId)
);

/* =====================================================
   NOTIFICATIONS
===================================================== */
CREATE TABLE Notifications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT,
    Message NVARCHAR(MAX),
    IsRead BIT,
    Date DATETIME,
    Type NVARCHAR(20),

    CONSTRAINT FK_Notifications_Users
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

/* =====================================================
   RESERVATIONS
===================================================== */
CREATE TABLE Reservations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT,
    UserId INT,
    Date DATETIME,
    Status NVARCHAR(50),

    CONSTRAINT FK_Reservations_Books
    FOREIGN KEY (BookId) REFERENCES Books(Id),

    CONSTRAINT FK_Reservations_Users
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

/* =====================================================
   ANNOUNCEMENTS
===================================================== */
CREATE TABLE Announcements (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255),
    Date DATETIME,
    Content NVARCHAR(MAX),
    Type NVARCHAR(50)
);

/* =====================================================
   DIGITAL RESOURCES
===================================================== */
CREATE TABLE DigitalResources (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255),
    Type NVARCHAR(50),
    Url NVARCHAR(255),
    Access NVARCHAR(50)
);

/* =====================================================
   DOCUMENTS
===================================================== */
CREATE TABLE Documents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255),
    Size NVARCHAR(50),
    Date DATETIME,
    Type NVARCHAR(50)
);



-- 1. Bảng Yêu Thích
CREATE TABLE Favorites (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    BookId INT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (BookId) REFERENCES Books(Id)
);





ALTER TABLE Users
ADD Wishlist NVARCHAR(MAX) NULL;


/* =====================================================
   INSERT USERS
===================================================== */
INSERT INTO Users
(Role, Email, PasswordHash, Avatar, Status,
 Name, Dob, Gender, NationalId, Phone, Address,
 JoinDate, CardExpiry, CardType, MaxBorrows, MaxDays)
VALUES
('Admin', 'admin@librix.com', 'hash_admin',
 'admin.png', 'Active',
 N'Nguyễn Văn Admin', '1985-05-15', N'Nam',
 '012345678901', '0909000001',
 N'Phòng CNTT - Trường Đại học ABC',
 '2020-09-01', '2030-09-01', N'Quản trị viên',
 20, 60),

('User', 'user@librix.com', 'hash_user',
 'user.png', 'Active',
 N'Trần Thị User', '2003-10-20', N'Nữ',
 '012345678902', '0909000002',
 N'KTX Trường Đại học ABC',
 '2023-09-01', '2027-09-01', N'Sinh viên',
 5, 14);

 INSERT INTO Users
(Role, Email, PasswordHash, Avatar, Status, Name, Dob, Gender, NationalId, Phone, Address, JoinDate, CardExpiry, CardType, MaxBorrows, MaxDays)
VALUES
('User', 'sv01@librix.com', 'hash_sv01', 'sv01.png', 'Active',
 N'Nguyễn Văn An', '2004-03-12', N'Nam', '012345670001', '0911000001',
 N'KTX A - Trường Đại học ABC', '2023-09-01', '2027-09-01', N'Sinh viên', 5, 14),

('User', 'sv02@librix.com', 'hash_sv02', 'sv02.png', 'Active',
 N'Lê Thị Bình', '2004-07-25', N'Nữ', '012345670002', '0911000002',
 N'KTX B - Trường Đại học ABC', '2023-09-01', '2027-09-01', N'Sinh viên', 5, 14),

('User', 'sv03@librix.com', 'hash_sv03', 'sv03.png', 'Active',
 N'Phạm Minh Châu', '2003-11-02', N'Nam', '012345670003', '0911000003',
 N'Quận 9, TP.HCM', '2022-09-01', '2026-09-01', N'Sinh viên', 5, 14),

('User', 'sv04@librix.com', 'hash_sv04', 'sv04.png', 'Active',
 N'Võ Thị Diễm', '2002-05-18', N'Nữ', '012345670004', '0911000004',
 N'Thủ Đức, TP.HCM', '2021-09-01', '2025-09-01', N'Sinh viên', 5, 14),

('User', 'sv05@librix.com', 'hash_sv05', 'sv05.png', 'Active',
 N'Trần Quốc Dũng', '2001-09-30', N'Nam', '012345670005', '0911000005',
 N'Bình Thạnh, TP.HCM', '2020-09-01', '2024-09-01', N'Sinh viên', 5, 14),

('User', 'sv06@librix.com', 'hash_sv06', 'sv06.png', 'Active',
 N'Nguyễn Thị Hạnh', '2004-01-14', N'Nữ', '012345670006', '0911000006',
 N'KTX C - Trường Đại học ABC', '2023-09-01', '2027-09-01', N'Sinh viên', 5, 14),

('User', 'sv07@librix.com', 'hash_sv07', 'sv07.png', 'Active',
 N'Đỗ Văn Khánh', '2003-06-09', N'Nam', '012345670007', '0911000007',
 N'Quận 7, TP.HCM', '2022-09-01', '2026-09-01', N'Sinh viên', 5, 14),

('User', 'sv08@librix.com', 'hash_sv08', 'sv08.png', 'Active',
 N'Hoàng Thị Lan', '2002-12-22', N'Nữ', '012345670008', '0911000008',
 N'Gò Vấp, TP.HCM', '2021-09-01', '2025-09-01', N'Sinh viên', 5, 14),

('User', 'sv09@librix.com', 'hash_sv09', 'sv09.png', 'Active',
 N'Bùi Đức Minh', '2003-04-05', N'Nam', '012345670009', '0911000009',
 N'Tân Bình, TP.HCM', '2022-09-01', '2026-09-01', N'Sinh viên', 5, 14),

('User', 'sv10@librix.com', 'hash_sv10', 'sv10.png', 'Active',
 N'Nguyễn Thị Ngọc', '2004-08-16', N'Nữ', '012345670010', '0911000010',
 N'KTX D - Trường Đại học ABC', '2023-09-01', '2027-09-01', N'Sinh viên', 5, 14);


/* =====================================================
   INSERT BOOKS
===================================================== */
INSERT INTO Books
(Title, Author, Category, Price, BorrowStock, SaleStock, CoverUrl, Description)
VALUES
-- ===== SÁCH MƯỢN =====
(N'Giáo Trình Lập Trình Cơ Bản', N'Nguyễn Văn A', N'Công nghệ thông tin', 120000, 15, 0,
 'giao-trinh-lap-trinh-co-ban.png',
 N'Giáo trình nhập môn lập trình cho sinh viên đại học.'),

(N'Lập Trình Hướng Đối Tượng Với C#', N'Trần Văn B', N'Công nghệ thông tin', 180000, 12, 0,
 'lap-trinh-huong-doi-tuong-csharp.png',
 N'Tài liệu học lập trình OOP bằng ngôn ngữ C#.'),

(N'Cơ Sở Dữ Liệu', N'Lê Văn C', N'Công nghệ thông tin', 160000, 14, 0,
 'co-so-du-lieu.png',
 N'Giáo trình hệ quản trị cơ sở dữ liệu dùng trong giảng dạy.'),

(N'Hệ Điều Hành', N'Phạm Văn D', N'Công nghệ thông tin', 170000, 10, 0,
 'he-dieu-hanh.png',
 N'Tài liệu nghiên cứu về cấu trúc và nguyên lý hệ điều hành.'),

(N'Mạng Máy Tính', N'Andrew S. Tanenbaum', N'Công nghệ thông tin', 220000, 8, 0,
 'mang-may-tinh.png',
 N'Giáo trình kinh điển về mạng máy tính.'),

(N'Cấu Trúc Dữ Liệu Và Giải Thuật', N'Nguyễn Văn E', N'Công nghệ thông tin', 190000, 11, 0,
 'cau-truc-du-lieu-va-giai-thuat.png',
 N'Kiến thức nền tảng về cấu trúc dữ liệu và thuật toán.'),

(N'Trí Tuệ Nhân Tạo', N'Stuart Russell', N'Khoa học máy tính', 260000, 7, 0,
 'tri-tue-nhan-tao.png',
 N'Tài liệu học thuật về trí tuệ nhân tạo.'),

(N'Học Máy Cơ Bản', N'Tom M. Mitchell', N'Khoa học máy tính', 280000, 6, 0,
 'hoc-may-co-ban.png',
 N'Giáo trình nhập môn machine learning.'),

(N'Nhập Môn Khoa Học Dữ Liệu', N'Joel Grus', N'Khoa học máy tính', 240000, 7, 0,
 'khoa-hoc-du-lieu.png',
 N'Tài liệu cơ bản về khoa học dữ liệu.'),

(N'Giải Tích 1', N'Nguyễn Đình Trí', N'Toán học', 130000, 20, 0,
 'giai-tich-1.png',
 N'Giáo trình giải tích dùng cho sinh viên năm nhất.'),

(N'Đại Số Tuyến Tính', N'Nguyễn Hữu Việt Hưng', N'Toán học', 140000, 18, 0,
 'dai-so-tuyen-tinh.png',
 N'Giáo trình đại số tuyến tính.'),

(N'Xác Suất Thống Kê', N'Phạm Văn G', N'Toán học', 150000, 16, 0,
 'xac-suat-thong-ke.png',
 N'Tài liệu xác suất thống kê ứng dụng.'),

(N'Vật Lý Đại Cương 1', N'David Halliday', N'Vật lý', 180000, 14, 0,
 'vat-ly-dai-cuong-1.png',
 N'Giáo trình vật lý cơ bản cho sinh viên kỹ thuật.'),

(N'Vật Lý Đại Cương 2', N'Robert Resnick', N'Vật lý', 185000, 12, 0,
 'vat-ly-dai-cuong-2.png',
 N'Giáo trình vật lý điện – từ.'),

(N'Hóa Học Đại Cương', N'Raymond Chang', N'Hóa học', 190000, 13, 0,
 'hoa-hoc-dai-cuong.png',
 N'Giáo trình hóa học đại cương.'),

(N'Sinh Học Đại Cương', N'Neil A. Campbell', N'Sinh học', 200000, 11, 0,
 'sinh-hoc-dai-cuong.png',
 N'Tài liệu sinh học nền tảng.'),

(N'Luật Hiến Pháp', N'Nguyễn Văn I', N'Luật', 140000, 10, 0,
 'luat-hien-phap.png',
 N'Giáo trình luật hiến pháp.'),

(N'Luật Dân Sự', N'Nguyễn Văn J', N'Luật', 160000, 9, 0,
 'luat-dan-su.png',
 N'Tài liệu luật dân sự cơ bản.'),

-- ===== SÁCH BÁN =====
(N'Phương Pháp Nghiên Cứu Khoa Học', N'Nguyễn Văn K', N'Tài liệu tham khảo', 130000, 0, 18,
 'phuong-phap-nghien-cuu-khoa-hoc.png',
 N'Tài liệu hướng dẫn nghiên cứu khoa học.'),

(N'Kỹ Năng Viết Báo Cáo Khoa Học', N'Lê Văn L', N'Tài liệu tham khảo', 120000, 0, 20,
 'ky-nang-viet-bao-cao-khoa-hoc.png',
 N'Hướng dẫn viết báo cáo và luận văn.'),

(N'Tạp Chí Khoa Học Và Công Nghệ', N'Bộ Khoa Học & Công Nghệ', N'Tạp chí khoa học', 80000, 0, 25,
 'tap-chi-khoa-hoc-cong-nghe.png',
 N'Tạp chí khoa học xuất bản định kỳ.'),

(N'Tạp Chí Kinh Tế Phát Triển', N'Viện Kinh Tế', N'Tạp chí khoa học', 90000, 0, 22,
 'tap-chi-kinh-te-phat-trien.png',
 N'Tạp chí nghiên cứu kinh tế.'),

(N'Tạp Chí Giáo Dục', N'Bộ Giáo Dục & Đào Tạo', N'Tạp chí khoa học', 85000, 0, 24,
 'tap-chi-giao-duc.png',
 N'Tạp chí nghiên cứu và phát triển giáo dục.'),

(N'Tạp Chí Khoa Học Máy Tính', N'IEEE', N'Tạp chí khoa học', 120000, 0, 20,
 'tap-chi-khoa-hoc-may-tinh.png',
 N'Tạp chí học thuật chuyên ngành CNTT.');





/* =====================================================
   INSERT ANNOUNCEMENTS
===================================================== */
INSERT INTO Announcements (Title, Date, Content, Type)
VALUES
(N'Thông báo nghỉ lễ 30/4 - 1/5', '2024-04-20',
 N'Thư viện sẽ đóng cửa nghỉ lễ từ ngày 30/4 đến hết ngày 1/5.', 'important'),

(N'Hội sách Mùa Thu 2024', '2024-08-15',
 N'Mời các bạn sinh viên tham gia hội sách thường niên.', 'event'),

(N'Cập nhật quy định mượn sách mới', '2024-03-01',
 N'Thời gian mượn tối đa cho giáo trình đã được tăng lên 2 tuần.', 'update');

/* =====================================================
   INSERT DIGITAL RESOURCES
===================================================== */
INSERT INTO DigitalResources (Title, Type, Url, Access)
VALUES
('ScienceDirect', 'Database', '#', 'Premium'),
('IEEE Xplore', 'Database', '#', 'Premium'),
('Project Gutenberg', 'E-Book', '#', 'Free'),
('SpringerLink', 'Journal', '#', 'Premium'),
('Google Scholar', 'Search Engine', '#', 'Free');

INSERT INTO DigitalResources (Title, Type, Url, Access)
VALUES
('ACM Digital Library', 'Database', '#', 'Premium'),
('Scopus', 'Database', '#', 'Premium'),
('Web of Science', 'Database', '#', 'Premium'),
('PubMed', 'Database', '#', 'Free'),
('JSTOR', 'Journal', '#', 'Premium'),
('ScienceOpen', 'Journal', '#', 'Free'),
('ERIC', 'Education Database', '#', 'Free'),
('DOAJ', 'Journal', '#', 'Free'),
('arXiv', 'Preprint', '#', 'Free'),
('SSRN', 'Preprint', '#', 'Free'),

('MIT OpenCourseWare', 'Course', '#', 'Free'),
('Coursera for Campus', 'Course', '#', 'Premium'),
('edX', 'Course', '#', 'Free'),
('Khan Academy', 'Course', '#', 'Free'),
('Udemy Business', 'Course', '#', 'Premium'),

('EBSCOhost', 'Database', '#', 'Premium'),
('ProQuest', 'Database', '#', 'Premium'),
('Taylor & Francis Online', 'Journal', '#', 'Premium'),
('Wiley Online Library', 'Journal', '#', 'Premium'),
('Oxford Academic', 'Journal', '#', 'Premium'),

('Vietnam Journals Online', 'Journal', '#', 'Free'),
('National Digital Library of Vietnam', 'Digital Library', '#', 'Free'),
('Open Research Library', 'E-Book', '#', 'Free'),
('Internet Archive Books', 'E-Book', '#', 'Free'),
('Open Textbook Library', 'E-Book', '#', 'Free'),

('Statista', 'Statistics', '#', 'Premium'),
('World Bank Data', 'Statistics', '#', 'Free'),
('OECD iLibrary', 'Statistics', '#', 'Premium'),
('UN Data', 'Statistics', '#', 'Free'),
('Data.gov', 'Open Data', '#', 'Free');


/* =====================================================
   INSERT DOCUMENTS
===================================================== */
INSERT INTO Documents (Title, Size, Date, Type)
VALUES
(N'Nội quy thư viện', '1.2 MB', '2024-01-01', 'PDF'),
(N'Hướng dẫn tra cứu OPAC', '2.5 MB', '2024-02-15', 'PDF'),
(N'Mẫu phiếu đăng ký thành viên', '500 KB', '2024-01-10', 'DOCX'),
(N'Quy định về bản quyền', '800 KB', '2024-03-05', 'PDF');

INSERT INTO Documents (Title, Size, Date, Type)
VALUES
(N'Quy chế sử dụng phòng đọc', '1.1 MB', '2024-01-05', 'PDF'),
(N'Hướng dẫn mượn – trả sách', '900 KB', '2024-01-08', 'PDF'),
(N'Sơ đồ thư viện', '750 KB', '2024-01-12', 'PDF'),
(N'Danh mục ngành đào tạo', '1.8 MB', '2024-02-01', 'PDF'),
(N'Quy định xử phạt vi phạm', '1.3 MB', '2024-02-03', 'PDF'),
(N'Hướng dẫn truy cập CSDL điện tử', '2.9 MB', '2024-02-10', 'PDF'),
(N'Mẫu đơn gia hạn thẻ thư viện', '420 KB', '2024-02-12', 'DOCX'),
(N'Mẫu đơn cấp lại thẻ thư viện', '430 KB', '2024-02-14', 'DOCX'),
(N'Hướng dẫn trích dẫn tài liệu APA', '1.6 MB', '2024-02-18', 'PDF'),
(N'Hướng dẫn trích dẫn tài liệu IEEE', '1.5 MB', '2024-02-18', 'PDF'),

(N'Quy định sử dụng tài nguyên số', '1.4 MB', '2024-03-01', 'PDF'),
(N'Danh sách tạp chí khoa học', '2.2 MB', '2024-03-03', 'PDF'),
(N'Báo cáo hoạt động thư viện 2023', '3.8 MB', '2024-03-10', 'PDF'),
(N'Kế hoạch bổ sung sách năm 2024', '2.6 MB', '2024-03-12', 'PDF'),
(N'Hướng dẫn tìm kiếm luận văn', '1.9 MB', '2024-03-15', 'PDF'),
(N'Danh mục sách mới tháng 3', '1.2 MB', '2024-03-20', 'PDF'),
(N'Mẫu phiếu đề xuất tài liệu', '480 KB', '2024-03-22', 'DOCX'),
(N'Báo cáo thống kê bạn đọc', '1.1 MB', '2024-03-25', 'XLSX'),
(N'Danh sách sách giáo trình', '2.4 MB', '2024-03-28', 'PDF'),
(N'Hướng dẫn sử dụng phòng máy', '1.0 MB', '2024-03-30', 'PDF'),

(N'Quy trình xử lý tài liệu', '1.7 MB', '2024-04-02', 'PDF'),
(N'Hướng dẫn đăng nhập hệ thống', '950 KB', '2024-04-05', 'PDF'),
(N'Báo cáo mượn trả theo khoa', '1.4 MB', '2024-04-08', 'XLSX'),
(N'Danh sách luận văn tốt nghiệp', '3.1 MB', '2024-04-10', 'PDF'),
(N'Hướng dẫn sử dụng thư viện số', '2.7 MB', '2024-04-12', 'PDF'),
(N'Kế hoạch đào tạo kỹ năng thông tin', '1.9 MB', '2024-04-15', 'PDF'),
(N'Thông báo nghỉ lễ thư viện', '300 KB', '2024-04-18', 'PDF'),
(N'Mẫu biên bản bàn giao sách', '520 KB', '2024-04-20', 'DOCX'),
(N'Danh mục cơ sở dữ liệu trực tuyến', '2.8 MB', '2024-04-22', 'PDF'),
(N'Thuyết trình giới thiệu thư viện', '4.5 MB', '2024-04-25', 'PPTX');


/* =====================================================
   INSERT TRANSACTIONS
===================================================== */
INSERT INTO Transactions
(UserId, UserName, TotalAmount, Date, Status)
VALUES
(2, N'Trần Thị User', 150000, GETDATE(), 'Completed'),
(2, N'Trần Thị User', 300000, GETDATE(), 'Borrowing');

INSERT INTO Transactions
(UserId, UserName, TotalAmount, Date, Status)
VALUES
(3, N'Nguyễn Văn An', 0, GETDATE(), 'Borrowing'),
(4, N'Lê Thị Bình', 0, GETDATE(), 'Borrowing'),
(5, N'Phạm Minh Châu', 0, GETDATE(), 'Borrowing'),
(6, N'Võ Thị Diễm', 180000, GETDATE(), 'Completed'),
(7, N'Trần Quốc Dũng', 260000, GETDATE(), 'Completed');


/* =====================================================
   INSERT TRANSACTION ITEMS
===================================================== */
INSERT INTO TransactionItems
(TransactionId, BookId, Quantity, Type, IsReturned, IsLost, DueDate, OrderStatus)
VALUES
-- Mua sách
(1, 4, 1, 'Sale', 1, 0, NULL, 'Completed'),

-- Mượn sách
(2, 1, 1, 'Borrow', 0, 0, DATEADD(DAY, 14, GETDATE()), 'Borrowing'),
(2, 2, 1, 'Borrow', 0, 0, DATEADD(DAY, 14, GETDATE()), 'Borrowing');

INSERT INTO TransactionItems
(TransactionId, BookId, Quantity, Type, IsReturned, IsLost, DueDate, ReturnDate, FineAmount, OrderStatus)
VALUES
-- Nguyễn Văn An mượn
(3, 1, 1, 'Borrow', 0, 0, DATEADD(DAY,14,GETDATE()), NULL, 0, 'Borrowing'),
(3, 3, 1, 'Borrow', 0, 0, DATEADD(DAY,14,GETDATE()), NULL, 0, 'Borrowing'),

-- Lê Thị Bình mượn
(4, 6, 1, 'Borrow', 1, 0, DATEADD(DAY,14,GETDATE()), GETDATE(), 0, 'Returned'),

-- Phạm Minh Châu mượn trễ hạn
(5, 11, 1, 'Borrow', 1, 0, DATEADD(DAY,14,GETDATE()), DATEADD(DAY,20,GETDATE()), 30000, 'Returned'),

-- Võ Thị Diễm mua
(6, 2, 1, 'Sale', 1, 0, NULL, GETDATE(), 0, 'Completed'),

-- Trần Quốc Dũng mua
(7, 7, 1, 'Sale', 1, 0, NULL, GETDATE(), 0, 'Completed');


/* =====================================================
   INSERT REVIEWS
===================================================== */
INSERT INTO Reviews
(BookId, UserId, UserName, UserAvatar, Rating, Comment, Date)
VALUES
(1,  2,  N'Trần Thị User',   'sv01.png', 5, N'Giáo trình rõ ràng, dễ tiếp cận.', GETDATE()),
(2,  3,  N'Nguyễn Văn An',   'sv02.png', 4, N'Nội dung cơ bản, phù hợp sinh viên.', GETDATE()),
(3,  4,  N'Lê Thị Bình',     'sv03.png', 5, N'Sách rất cần thiết cho môn học.', GETDATE()),
(4,  5,  N'Phạm Minh Châu',  'sv04.png', 4, N'Tài liệu chi tiết, có chiều sâu.', GETDATE()),
(5,  6,  N'Võ Thị Diễm',     'sv05.png', 5, N'Giáo trình rất hữu ích.', GETDATE()),
(6,  7,  N'Nguyễn Quốc Huy', 'sv06.png', 4, N'Giải thích rõ ràng, dễ hiểu.', GETDATE()),
(7,  8,  N'Trần Minh Long',  'sv07.png', 5, N'Tài liệu học thuật tốt.', GETDATE()),
(8,  9,  N'Lê Hoàng Nam',    'sv08.png', 5, N'Nội dung logic, trình bày đẹp.', GETDATE()),
(9,  10, N'Nguyễn Thị Mai',  'sv09.png', 4, N'Dễ áp dụng vào học tập.', GETDATE()),
(10, 11, N'Phan Văn Khoa',   'sv10.png', 5, N'Tài liệu tham khảo rất tốt.', GETDATE()),

(11, 2,  N'Trần Thị User',   'sv01.png', 5, N'Giáo trình toán chuẩn xác.', GETDATE()),
(12, 3,  N'Nguyễn Văn An',   'sv02.png', 4, N'Đại số tuyến tính dễ học.', GETDATE()),
(13, 4,  N'Lê Thị Bình',     'sv03.png', 5, N'Xác suất thống kê rõ ràng.', GETDATE()),
(14, 5,  N'Phạm Minh Châu',  'sv04.png', 4, N'Vật lý đại cương đầy đủ.', GETDATE()),
(15, 6,  N'Võ Thị Diễm',     'sv05.png', 4, N'Nội dung điện từ học tốt.', GETDATE()),
(16, 7,  N'Nguyễn Quốc Huy', 'sv06.png', 5, N'Hóa học dễ tiếp cận.', GETDATE()),
(17, 8,  N'Trần Minh Long',  'sv07.png', 5, N'Sinh học trình bày khoa học.', GETDATE()),
(18, 9,  N'Lê Hoàng Nam',    'sv08.png', 4, N'Kinh tế vi mô dễ hiểu.', GETDATE()),
(19, 10, N'Nguyễn Thị Mai',  'sv09.png', 4, N'Kinh tế vĩ mô có ví dụ hay.', GETDATE()),
(20, 11, N'Phan Văn Khoa',   'sv10.png', 5, N'Kế toán căn bản rất cần thiết.', GETDATE()),

(21, 2,  N'Trần Thị User',   'sv01.png', 4, N'Quản trị học mang tính thực tiễn.', GETDATE()),
(22, 3,  N'Nguyễn Văn An',   'sv02.png', 5, N'Marketing căn bản dễ tiếp cận.', GETDATE()),
(23, 4,  N'Lê Thị Bình',     'sv03.png', 4, N'Luật hiến pháp trình bày tốt.', GETDATE()),
(24, 5,  N'Phạm Minh Châu',  'sv04.png', 4, N'Luật dân sự dễ hiểu.', GETDATE())


 /* =====================================================
   INSERT Announcements
===================================================== */
INSERT INTO Announcements
(Title, Date, Content, Type)
VALUES
(N'Gia hạn thời gian mượn sách', GETDATE(),
 N'Sinh viên được gia hạn thêm 7 ngày cho giáo trình.', 'update'),

(N'Bổ sung giáo trình CNTT mới', GETDATE(),
 N'Thư viện đã nhập thêm sách Trí Tuệ Nhân Tạo và Khoa Học Dữ Liệu.', 'news');

 INSERT INTO Announcements
(Title, Date, Content, Type)
VALUES
(N'Gia hạn thời gian mượn sách', GETDATE(),
 N'Sinh viên được gia hạn thêm 7 ngày cho giáo trình.', 'update'),

(N'Bổ sung giáo trình CNTT mới', GETDATE(),
 N'Thư viện đã nhập thêm sách Trí Tuệ Nhân Tạo và Khoa Học Dữ Liệu.', 'news');


/* =====================================================
   INSERT NOTIFICATIONS
===================================================== */
INSERT INTO Notifications
(UserId, Message, IsRead, Date, Type)
VALUES
(2, N'Bạn đã mượn sách thành công.', 0, GETDATE(), 'borrow'),
(2, N'Đơn mua sách đã hoàn tất.', 1, GETDATE(), 'sale'),
(1, N'Có giao dịch mới từ người dùng.', 0, GETDATE(), 'admin');

INSERT INTO Notifications
(UserId, Message, IsRead, Date, Type)
VALUES
(3, N'Bạn đã mượn sách thành công.', 0, GETDATE(), 'borrow'),
(4, N'Bạn đã trả sách đúng hạn.', 1, GETDATE(), 'return'),
(5, N'Bạn trả sách trễ hạn. Phí phạt: 30.000đ', 0, GETDATE(), 'fine'),
(6, N'Đơn mua sách của bạn đã hoàn tất.', 1, GETDATE(), 'sale'),
(1, N'Có giao dịch mượn sách mới.', 0, GETDATE(), 'admin');


/* =====================================================
   INSERT RESERVATIONS
===================================================== */
INSERT INTO Reservations
(BookId, UserId, Date, Status)
VALUES
(3, 2, GETDATE(), 'Pending'),
(1, 2, GETDATE(), 'Approved');

INSERT INTO Reservations
(BookId, UserId, Date, Status)
VALUES
(5, 3, GETDATE(), 'Pending'),
(8, 4, GETDATE(), 'Approved'),
(12, 5, GETDATE(), 'Pending'),
(18, 6, GETDATE(), 'Rejected');



/* =====================================================
  SELECT
===================================================== */

SELECT * FROM Users;
SELECT * FROM Books;
SELECT * FROM Transactions;
SELECT * FROM TransactionItems;
SELECT * FROM Reviews;
SELECT * FROM Notifications;
SELECT * FROM Reservations;
SELECT * FROM Announcements;
SELECT * FROM DigitalResources;
SELECT * FROM Documents;

