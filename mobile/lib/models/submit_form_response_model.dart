import 'user_model.dart';

class SubmitFormResponseModel {
  final UserModel user;
  final BuddyResponseModel? buddy;
  final String? message;

  SubmitFormResponseModel({required this.user, this.buddy, this.message});

  factory SubmitFormResponseModel.fromJson(Map<String, dynamic> json) {
    // Check if it's a buddy created response
    if (json['message'] == 'Buddy created successfully') {
      return SubmitFormResponseModel(
        user: UserModel.fromJson(json['user']),
        buddy: json['buddy'] != null
            ? BuddyResponseModel.fromJson(json['buddy'])
            : null,
        message: json['message'],
      );
    } else {
      // Regular user response
      return SubmitFormResponseModel(user: UserModel.fromJson(json));
    }
  }

  bool get isBuddyCreated => buddy != null;
}

class BuddyResponseModel {
  final String id;
  final String userId1;
  final String userId2;
  final String codeRef;

  BuddyResponseModel({
    required this.id,
    required this.userId1,
    required this.userId2,
    required this.codeRef,
  });

  factory BuddyResponseModel.fromJson(Map<String, dynamic> json) {
    return BuddyResponseModel(
      id: json['id']?.toString() ?? '',
      userId1: json['userId1']?.toString() ?? '',
      userId2: json['userId2']?.toString() ?? '',
      codeRef: json['codeRef'] ?? '',
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'userId1': userId1,
      'userId2': userId2,
      'codeRef': codeRef,
    };
  }
}
