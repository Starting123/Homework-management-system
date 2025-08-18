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
  }) async {
    return await _dioService.tryPostAsync(
      '$endpoints/submit-form',
      data: {
        'lineUserId': lineUserId,
        'firstName': firstName,
        'lastName': lastName,
        'nickname': nickname,
        'lineId': lineId,
      },
    );
  }
}
