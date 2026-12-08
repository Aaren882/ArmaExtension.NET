#pragma once
#include <cstdint>
#ifdef _WIN32
#include <windows.h> // GetModuleHandle, GetProcAddress
#else // Linux
#include <dlfcn.h> // dlopen, dlclose, dlsym
#endif

#ifdef _WIN32
#define DLLEXPORT __declspec (dllexport)
#define CALL_CONVENTION __stdcall
#else // Linux
#if __GNUC__ >= 4
#define DLLEXPORT __attribute__ ((visibility ("default")))
#else
#define DLLEXPORT __attribute__((dllexport))
#endif

#define CALL_CONVENTION
#endif

extern "C"
{
    typedef void CALL_CONVENTION RVExtensionRequestContextProc();

	// Tools
	void CALL_CONVENTION Version(char* output, unsigned int outputSize);
	RVExtensionRequestContextProc *CALL_CONVENTION GetRVExtensionRequestContextProc();
	inline const void* CALL_CONVENTION FindRVFunction(const char *name);

	//- RV FeatureFlags
	DLLEXPORT inline uint64_t RVExtensionFeatureFlags = 0;
	uint64_t CALL_CONVENTION GetRVExtensionFeatureFlags() {
		return RVExtensionFeatureFlags;
	}
	void CALL_CONVENTION SetRVExtensionFeatureFlags(uint64_t value) {
		RVExtensionFeatureFlags = value;
	}
}
