import 'dart:async';

import 'package:dio/dio.dart';
import 'package:get/get.dart' show Get, Inst;

import '../constants/endpoints.dart';
import '../controller/loading_controller.dart';

class DioService {
  static BaseOptions options = BaseOptions(
    baseUrl: Endpoints.baseUrl,
    receiveTimeout: Duration(seconds: 30),
    connectTimeout: Duration(seconds: 30),
    followRedirects: true,
  );

  late final Dio _dio;
  final LoadingController loadingController = Get.find<LoadingController>();

  DioService({required Dio dioClient}) {
    _dio = dioClient;
  }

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
      loadingController.showLoading();
      final response = await _dio.get(
        uri,
        queryParameters: queryParameters,
        options: Options(responseType: responseType),
        cancelToken: cancelToken,
        onReceiveProgress: onReceiveProgress,
      );

      loadingController.hideLoading();

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {
      loadingController.hideLoading();
    }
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
      loadingController.showLoading();
      final response = await _dio.post(
        uri,
        data: data,
        queryParameters: queryParameters,
        options: Options(contentType: contentType),
        cancelToken: cancelToken,
        onSendProgress: onSendProgress,
        onReceiveProgress: onReceiveProgress,
      );

      loadingController.hideLoading();

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {
      loadingController.hideLoading();
    }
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
      loadingController.showLoading();
      final response = await _dio.put(
        uri,
        data: data,
        queryParameters: queryParameters,
        options: Options(contentType: contentType),
        cancelToken: cancelToken,
        onSendProgress: onSendProgress,
        onReceiveProgress: onReceiveProgress,
      );

      loadingController.hideLoading();

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {
      loadingController.hideLoading();
    }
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
      loadingController.showLoading();
      final response = await _dio.delete(
        uri,
        data: data,
        queryParameters: queryParameters,
        options: Options(),
        cancelToken: cancelToken,
      );

      loadingController.hideLoading();

      return response;
    } on DioException catch (ex) {
      final errorResponse = ex.response;

      if (errorResponse != null) {
        return errorResponse;
      }

      rethrow;
    } finally {
      loadingController.hideLoading();
    }
  }
}
