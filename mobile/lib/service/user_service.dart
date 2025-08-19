import 'package:dio/dio.dart';
import 'package:mobile/constants/endpoints.dart';

import 'dio_service.dart';

final _dio = Dio();

class UserService {
  final _dioService = DioService(dioClient: _dio);

  static const String endpoints = '${Endpoints.baseUrl}/user';

  Future<Response> loginWithLine(String lineUserId) async {
    return _dioService.tryPostAsync(
      '$endpoints/login-line',
      data: {'lineUserId': lineUserId},
    );
  }

  Future<Response> submitUserForm({
    required String lineUserId,
    required String firstName,
    required String lastName,
    required String nickname,
    required String lineId,
    String? code,
  }) async {
    final data = {
      'lineUserId': lineUserId,
      'firstName': firstName,
      'lastName': lastName,
      'nickname': nickname,
      'lineId': lineId,
    };

    // Only add code if it's not null or empty
    if (code != null && code.isNotEmpty) {
      data['code'] = code;
    }

    return await _dioService.tryPostAsync('$endpoints/submit-form', data: data);
  }
}
