class UserModel {
  final String userId;
  final String firstName;
  final String lastName;
  final String nickname;
  final String lineUserId;
  final String lineId;
  final String? linePictureUrl;
  final String role;

  UserModel({
    required this.userId,
    required this.firstName,
    required this.lastName,
    required this.nickname,
    required this.lineUserId,
    required this.lineId,
    this.linePictureUrl,
    required this.role,
  });

  factory UserModel.fromJson(Map<String, dynamic> json) {
    return UserModel(
      userId: json['userId']?.toString() ?? '',
      firstName: json['firstName'] ?? '',
      lastName: json['lastName'] ?? '',
      nickname: json['nickname'] ?? '',
      lineUserId: json['lineUserId'] ?? '',
      lineId: json['lineId'] ?? '',
      linePictureUrl: json['linePictureUrl'],
      role: json['role'] ?? 'Student',
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'userId': userId,
      'firstName': firstName,
      'lastName': lastName,
      'nickname': nickname,
      'lineUserId': lineUserId,
      'lineId': lineId,
      'linePictureUrl': linePictureUrl,
      'role': role,
    };
  }

  String get fullName => '$firstName $lastName'.trim();
  String get displayName => nickname.isNotEmpty ? nickname : fullName;
}
