import 'dart:async';

import 'package:dio/dio.dart';

import '../constants/endpoints.dart';

class DioService {
  static BaseOptions options = BaseOptions(
    baseUrl: Endpoints.baseUrl,
    receiveTimeout: Duration(seconds: 30),
    connectTimeout: Duration(seconds: 30),
    followRedirects: true,
  );

  late final Dio _dio;

  Future<Response> tryGetAsync(
    String uri, {
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
    ProgressCallback? onReceiveProgress,
    bool requiresAuthToken = false,
    ResponseType? responseType,
  }) async {
    try {
      final response = await _dio.get(
        uri,
        queryParameters: queryParameters,
        options: Options(responseType: responseType),
        cancelToken: cancelToken,
        onReceiveProgress: onReceiveProgress,
      );

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {}
  }

  Future<Response> tryPostAsync(
    String uri, {
    dynamic data,
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
    ProgressCallback? onSendProgress,
    ProgressCallback? onReceiveProgress,
    bool requiresAuthToken = false,
    String contentType = 'application/json',
  }) async {
    try {
      final Response response = await _dio.post(
        uri,
        data: data,
        queryParameters: queryParameters,
        options: Options(contentType: contentType),
        cancelToken: cancelToken,
        onSendProgress: onSendProgress,
        onReceiveProgress: onReceiveProgress,
      );

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {}
  }

  Future<Response> tryPutAsync(
    String uri, {
    dynamic data,
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
    ProgressCallback? onSendProgress,
    ProgressCallback? onReceiveProgress,
    bool requiresAuthToken = false,
    String contentType = 'application/json',
  }) async {
    try {
      final Response response = await _dio.put(
        uri,
        data: data,
        queryParameters: queryParameters,
        options: Options(contentType: contentType),
        cancelToken: cancelToken,
        onSendProgress: onSendProgress,
        onReceiveProgress: onReceiveProgress,
      );

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {}
  }

  Future<Response> tryDeleteAsync(
    String uri, {
    dynamic data,
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
    ProgressCallback? onSendProgress,
    ProgressCallback? onReceiveProgress,
    bool requiresAuthToken = false,
  }) async {
    try {
      final Response response = await _dio.delete(
        uri,
        data: data,
        queryParameters: queryParameters,
        options: Options(),
        cancelToken: cancelToken,
      );

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {}
  }
}
