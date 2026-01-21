var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i220 = root || request.c( 'UnityEngine.JointSpring' )
  var i221 = data
  i220.spring = i221[0]
  i220.damper = i221[1]
  i220.targetPosition = i221[2]
  return i220
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i222 = root || request.c( 'UnityEngine.JointMotor' )
  var i223 = data
  i222.m_TargetVelocity = i223[0]
  i222.m_Force = i223[1]
  i222.m_FreeSpin = i223[2]
  return i222
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i224 = root || request.c( 'UnityEngine.JointLimits' )
  var i225 = data
  i224.m_Min = i225[0]
  i224.m_Max = i225[1]
  i224.m_Bounciness = i225[2]
  i224.m_BounceMinVelocity = i225[3]
  i224.m_ContactDistance = i225[4]
  i224.minBounce = i225[5]
  i224.maxBounce = i225[6]
  return i224
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i226 = root || request.c( 'UnityEngine.JointDrive' )
  var i227 = data
  i226.m_PositionSpring = i227[0]
  i226.m_PositionDamper = i227[1]
  i226.m_MaximumForce = i227[2]
  i226.m_UseAcceleration = i227[3]
  return i226
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i228 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i229 = data
  i228.m_Spring = i229[0]
  i228.m_Damper = i229[1]
  return i228
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i230 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i231 = data
  i230.m_Limit = i231[0]
  i230.m_Bounciness = i231[1]
  i230.m_ContactDistance = i231[2]
  return i230
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i232 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i233 = data
  i232.m_ExtremumSlip = i233[0]
  i232.m_ExtremumValue = i233[1]
  i232.m_AsymptoteSlip = i233[2]
  i232.m_AsymptoteValue = i233[3]
  i232.m_Stiffness = i233[4]
  return i232
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i234 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i235 = data
  i234.m_LowerAngle = i235[0]
  i234.m_UpperAngle = i235[1]
  return i234
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i236 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i237 = data
  i236.m_MotorSpeed = i237[0]
  i236.m_MaximumMotorTorque = i237[1]
  return i236
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i238 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i239 = data
  i238.m_DampingRatio = i239[0]
  i238.m_Frequency = i239[1]
  i238.m_Angle = i239[2]
  return i238
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i240 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i241 = data
  i240.m_LowerTranslation = i241[0]
  i240.m_UpperTranslation = i241[1]
  return i240
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i242 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i243 = data
  i242.name = i243[0]
  i242.index = i243[1]
  i242.startup = !!i243[2]
  return i242
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i244 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i245 = data
  i244.aspect = i245[0]
  i244.orthographic = !!i245[1]
  i244.orthographicSize = i245[2]
  i244.backgroundColor = new pc.Color(i245[3], i245[4], i245[5], i245[6])
  i244.nearClipPlane = i245[7]
  i244.farClipPlane = i245[8]
  i244.fieldOfView = i245[9]
  i244.depth = i245[10]
  i244.clearFlags = i245[11]
  i244.cullingMask = i245[12]
  i244.rect = i245[13]
  request.r(i245[14], i245[15], 0, i244, 'targetTexture')
  i244.usePhysicalProperties = !!i245[16]
  i244.focalLength = i245[17]
  i244.sensorSize = new pc.Vec2( i245[18], i245[19] )
  i244.lensShift = new pc.Vec2( i245[20], i245[21] )
  i244.gateFit = i245[22]
  i244.commandBufferCount = i245[23]
  i244.cameraType = i245[24]
  i244.enabled = !!i245[25]
  return i244
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i246 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i247 = data
  i246.name = i247[0]
  i246.tagId = i247[1]
  i246.enabled = !!i247[2]
  i246.isStatic = !!i247[3]
  i246.layer = i247[4]
  return i246
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i248 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i249 = data
  i248.pivot = new pc.Vec2( i249[0], i249[1] )
  i248.anchorMin = new pc.Vec2( i249[2], i249[3] )
  i248.anchorMax = new pc.Vec2( i249[4], i249[5] )
  i248.sizeDelta = new pc.Vec2( i249[6], i249[7] )
  i248.anchoredPosition3D = new pc.Vec3( i249[8], i249[9], i249[10] )
  i248.rotation = new pc.Quat(i249[11], i249[12], i249[13], i249[14])
  i248.scale = new pc.Vec3( i249[15], i249[16], i249[17] )
  return i248
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i250 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i251 = data
  i250.planeDistance = i251[0]
  i250.referencePixelsPerUnit = i251[1]
  i250.isFallbackOverlay = !!i251[2]
  i250.renderMode = i251[3]
  i250.renderOrder = i251[4]
  i250.sortingLayerName = i251[5]
  i250.sortingOrder = i251[6]
  i250.scaleFactor = i251[7]
  request.r(i251[8], i251[9], 0, i250, 'worldCamera')
  i250.overrideSorting = !!i251[10]
  i250.pixelPerfect = !!i251[11]
  i250.targetDisplay = i251[12]
  i250.overridePixelPerfect = !!i251[13]
  i250.enabled = !!i251[14]
  return i250
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i252 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i253 = data
  i252.m_UiScaleMode = i253[0]
  i252.m_ReferencePixelsPerUnit = i253[1]
  i252.m_ScaleFactor = i253[2]
  i252.m_ReferenceResolution = new pc.Vec2( i253[3], i253[4] )
  i252.m_ScreenMatchMode = i253[5]
  i252.m_MatchWidthOrHeight = i253[6]
  i252.m_PhysicalUnit = i253[7]
  i252.m_FallbackScreenDPI = i253[8]
  i252.m_DefaultSpriteDPI = i253[9]
  i252.m_DynamicPixelsPerUnit = i253[10]
  i252.m_PresetInfoIsWorld = !!i253[11]
  return i252
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i254 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i255 = data
  i254.m_IgnoreReversedGraphics = !!i255[0]
  i254.m_BlockingObjects = i255[1]
  i254.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i255[2] )
  return i254
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i256 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i257 = data
  i256.cullTransparentMesh = !!i257[0]
  return i256
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i258 = root || request.c( 'UnityEngine.UI.Image' )
  var i259 = data
  request.r(i259[0], i259[1], 0, i258, 'm_Sprite')
  i258.m_Type = i259[2]
  i258.m_PreserveAspect = !!i259[3]
  i258.m_FillCenter = !!i259[4]
  i258.m_FillMethod = i259[5]
  i258.m_FillAmount = i259[6]
  i258.m_FillClockwise = !!i259[7]
  i258.m_FillOrigin = i259[8]
  i258.m_UseSpriteMesh = !!i259[9]
  i258.m_PixelsPerUnitMultiplier = i259[10]
  request.r(i259[11], i259[12], 0, i258, 'm_Material')
  i258.m_Maskable = !!i259[13]
  i258.m_Color = new pc.Color(i259[14], i259[15], i259[16], i259[17])
  i258.m_RaycastTarget = !!i259[18]
  i258.m_RaycastPadding = new pc.Vec4( i259[19], i259[20], i259[21], i259[22] )
  return i258
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i260 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i261 = data
  i260.m_Alpha = i261[0]
  i260.m_Interactable = !!i261[1]
  i260.m_BlocksRaycasts = !!i261[2]
  i260.m_IgnoreParentGroups = !!i261[3]
  i260.enabled = !!i261[4]
  return i260
}

Deserializers["TestUnityTask"] = function (request, data, root) {
  var i262 = root || request.c( 'TestUnityTask' )
  var i263 = data
  request.r(i263[0], i263[1], 0, i262, 'testObject')
  request.r(i263[2], i263[3], 0, i262, 'canvasGroup')
  request.r(i263[4], i263[5], 0, i262, 'testImage')
  i262.targetPosition = new pc.Vec3( i263[6], i263[7], i263[8] )
  i262.targetScale = new pc.Vec3( i263[9], i263[10], i263[11] )
  i262.duration = i263[12]
  return i262
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i264 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i265 = data
  request.r(i265[0], i265[1], 0, i264, 'm_FirstSelected')
  i264.m_sendNavigationEvents = !!i265[2]
  i264.m_DragThreshold = i265[3]
  return i264
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i266 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i267 = data
  i266.m_HorizontalAxis = i267[0]
  i266.m_VerticalAxis = i267[1]
  i266.m_SubmitButton = i267[2]
  i266.m_CancelButton = i267[3]
  i266.m_InputActionsPerSecond = i267[4]
  i266.m_RepeatDelay = i267[5]
  i266.m_ForceModuleActive = !!i267[6]
  i266.m_SendPointerHoverToParent = !!i267[7]
  return i266
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i268 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i269 = data
  i268.ambientIntensity = i269[0]
  i268.reflectionIntensity = i269[1]
  i268.ambientMode = i269[2]
  i268.ambientLight = new pc.Color(i269[3], i269[4], i269[5], i269[6])
  i268.ambientSkyColor = new pc.Color(i269[7], i269[8], i269[9], i269[10])
  i268.ambientGroundColor = new pc.Color(i269[11], i269[12], i269[13], i269[14])
  i268.ambientEquatorColor = new pc.Color(i269[15], i269[16], i269[17], i269[18])
  i268.fogColor = new pc.Color(i269[19], i269[20], i269[21], i269[22])
  i268.fogEndDistance = i269[23]
  i268.fogStartDistance = i269[24]
  i268.fogDensity = i269[25]
  i268.fog = !!i269[26]
  request.r(i269[27], i269[28], 0, i268, 'skybox')
  i268.fogMode = i269[29]
  var i271 = i269[30]
  var i270 = []
  for(var i = 0; i < i271.length; i += 1) {
    i270.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i271[i + 0]) );
  }
  i268.lightmaps = i270
  i268.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i269[31], i268.lightProbes)
  i268.lightmapsMode = i269[32]
  i268.mixedBakeMode = i269[33]
  i268.environmentLightingMode = i269[34]
  i268.ambientProbe = new pc.SphericalHarmonicsL2(i269[35])
  i268.referenceAmbientProbe = new pc.SphericalHarmonicsL2(i269[36])
  i268.useReferenceAmbientProbe = !!i269[37]
  request.r(i269[38], i269[39], 0, i268, 'customReflection')
  request.r(i269[40], i269[41], 0, i268, 'defaultReflection')
  i268.defaultReflectionMode = i269[42]
  i268.defaultReflectionResolution = i269[43]
  i268.sunLightObjectId = i269[44]
  i268.pixelLightCount = i269[45]
  i268.defaultReflectionHDR = !!i269[46]
  i268.hasLightDataAsset = !!i269[47]
  i268.hasManualGenerate = !!i269[48]
  return i268
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i274 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i275 = data
  request.r(i275[0], i275[1], 0, i274, 'lightmapColor')
  request.r(i275[2], i275[3], 0, i274, 'lightmapDirection')
  return i274
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i276 = root || new UnityEngine.LightProbes()
  var i277 = data
  return i276
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i284 = root || new pc.UnityMaterial()
  var i285 = data
  i284.name = i285[0]
  request.r(i285[1], i285[2], 0, i284, 'shader')
  i284.renderQueue = i285[3]
  i284.enableInstancing = !!i285[4]
  var i287 = i285[5]
  var i286 = []
  for(var i = 0; i < i287.length; i += 1) {
    i286.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i287[i + 0]) );
  }
  i284.floatParameters = i286
  var i289 = i285[6]
  var i288 = []
  for(var i = 0; i < i289.length; i += 1) {
    i288.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i289[i + 0]) );
  }
  i284.colorParameters = i288
  var i291 = i285[7]
  var i290 = []
  for(var i = 0; i < i291.length; i += 1) {
    i290.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i291[i + 0]) );
  }
  i284.vectorParameters = i290
  var i293 = i285[8]
  var i292 = []
  for(var i = 0; i < i293.length; i += 1) {
    i292.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i293[i + 0]) );
  }
  i284.textureParameters = i292
  var i295 = i285[9]
  var i294 = []
  for(var i = 0; i < i295.length; i += 1) {
    i294.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i295[i + 0]) );
  }
  i284.materialFlags = i294
  return i284
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i298 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i299 = data
  i298.name = i299[0]
  i298.value = i299[1]
  return i298
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i302 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i303 = data
  i302.name = i303[0]
  i302.value = new pc.Color(i303[1], i303[2], i303[3], i303[4])
  return i302
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i306 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i307 = data
  i306.name = i307[0]
  i306.value = new pc.Vec4( i307[1], i307[2], i307[3], i307[4] )
  return i306
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i310 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i311 = data
  i310.name = i311[0]
  request.r(i311[1], i311[2], 0, i310, 'value')
  return i310
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i314 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i315 = data
  i314.name = i315[0]
  i314.enabled = !!i315[1]
  return i314
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i316 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i317 = data
  var i319 = i317[0]
  var i318 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i319.length; i += 1) {
    i318.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i319[i + 0]));
  }
  i316.ShaderCompilationErrors = i318
  i316.name = i317[1]
  i316.guid = i317[2]
  var i321 = i317[3]
  var i320 = []
  for(var i = 0; i < i321.length; i += 1) {
    i320.push( i321[i + 0] );
  }
  i316.shaderDefinedKeywords = i320
  var i323 = i317[4]
  var i322 = []
  for(var i = 0; i < i323.length; i += 1) {
    i322.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i323[i + 0]) );
  }
  i316.passes = i322
  var i325 = i317[5]
  var i324 = []
  for(var i = 0; i < i325.length; i += 1) {
    i324.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i325[i + 0]) );
  }
  i316.usePasses = i324
  var i327 = i317[6]
  var i326 = []
  for(var i = 0; i < i327.length; i += 1) {
    i326.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i327[i + 0]) );
  }
  i316.defaultParameterValues = i326
  request.r(i317[7], i317[8], 0, i316, 'unityFallbackShader')
  i316.readDepth = !!i317[9]
  i316.hasDepthOnlyPass = !!i317[10]
  i316.isCreatedByShaderGraph = !!i317[11]
  i316.disableBatching = !!i317[12]
  i316.compiled = !!i317[13]
  return i316
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i330 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i331 = data
  i330.shaderName = i331[0]
  i330.errorMessage = i331[1]
  return i330
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i336 = root || new pc.UnityShaderPass()
  var i337 = data
  i336.id = i337[0]
  i336.subShaderIndex = i337[1]
  i336.name = i337[2]
  i336.passType = i337[3]
  i336.grabPassTextureName = i337[4]
  i336.usePass = !!i337[5]
  i336.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[6], i336.zTest)
  i336.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[7], i336.zWrite)
  i336.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[8], i336.culling)
  i336.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i337[9], i336.blending)
  i336.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i337[10], i336.alphaBlending)
  i336.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[11], i336.colorWriteMask)
  i336.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[12], i336.offsetUnits)
  i336.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[13], i336.offsetFactor)
  i336.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[14], i336.stencilRef)
  i336.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[15], i336.stencilReadMask)
  i336.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i337[16], i336.stencilWriteMask)
  i336.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i337[17], i336.stencilOp)
  i336.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i337[18], i336.stencilOpFront)
  i336.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i337[19], i336.stencilOpBack)
  var i339 = i337[20]
  var i338 = []
  for(var i = 0; i < i339.length; i += 1) {
    i338.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i339[i + 0]) );
  }
  i336.tags = i338
  var i341 = i337[21]
  var i340 = []
  for(var i = 0; i < i341.length; i += 1) {
    i340.push( i341[i + 0] );
  }
  i336.passDefinedKeywords = i340
  var i343 = i337[22]
  var i342 = []
  for(var i = 0; i < i343.length; i += 1) {
    i342.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i343[i + 0]) );
  }
  i336.passDefinedKeywordGroups = i342
  var i345 = i337[23]
  var i344 = []
  for(var i = 0; i < i345.length; i += 1) {
    i344.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i345[i + 0]) );
  }
  i336.variants = i344
  var i347 = i337[24]
  var i346 = []
  for(var i = 0; i < i347.length; i += 1) {
    i346.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i347[i + 0]) );
  }
  i336.excludedVariants = i346
  i336.hasDepthReader = !!i337[25]
  return i336
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i348 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i349 = data
  i348.val = i349[0]
  i348.name = i349[1]
  return i348
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i350 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i351 = data
  i350.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i351[0], i350.src)
  i350.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i351[1], i350.dst)
  i350.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i351[2], i350.op)
  return i350
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i352 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i353 = data
  i352.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i353[0], i352.pass)
  i352.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i353[1], i352.fail)
  i352.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i353[2], i352.zFail)
  i352.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i353[3], i352.comp)
  return i352
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i356 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i357 = data
  i356.name = i357[0]
  i356.value = i357[1]
  return i356
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i360 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i361 = data
  var i363 = i361[0]
  var i362 = []
  for(var i = 0; i < i363.length; i += 1) {
    i362.push( i363[i + 0] );
  }
  i360.keywords = i362
  i360.hasDiscard = !!i361[1]
  return i360
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i366 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i367 = data
  i366.passId = i367[0]
  i366.subShaderIndex = i367[1]
  var i369 = i367[2]
  var i368 = []
  for(var i = 0; i < i369.length; i += 1) {
    i368.push( i369[i + 0] );
  }
  i366.keywords = i368
  i366.vertexProgram = i367[3]
  i366.fragmentProgram = i367[4]
  i366.exportedForWebGl2 = !!i367[5]
  i366.readDepth = !!i367[6]
  return i366
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i372 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i373 = data
  request.r(i373[0], i373[1], 0, i372, 'shader')
  i372.pass = i373[2]
  return i372
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i376 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i377 = data
  i376.name = i377[0]
  i376.type = i377[1]
  i376.value = new pc.Vec4( i377[2], i377[3], i377[4], i377[5] )
  i376.textureValue = i377[6]
  i376.shaderPropertyFlag = i377[7]
  return i376
}

Deserializers["DG.Tweening.Core.DOTweenSettings"] = function (request, data, root) {
  var i378 = root || request.c( 'DG.Tweening.Core.DOTweenSettings' )
  var i379 = data
  i378.useSafeMode = !!i379[0]
  i378.safeModeOptions = request.d('DG.Tweening.Core.DOTweenSettings+SafeModeOptions', i379[1], i378.safeModeOptions)
  i378.timeScale = i379[2]
  i378.unscaledTimeScale = i379[3]
  i378.useSmoothDeltaTime = !!i379[4]
  i378.maxSmoothUnscaledTime = i379[5]
  i378.rewindCallbackMode = i379[6]
  i378.showUnityEditorReport = !!i379[7]
  i378.logBehaviour = i379[8]
  i378.drawGizmos = !!i379[9]
  i378.defaultRecyclable = !!i379[10]
  i378.defaultAutoPlay = i379[11]
  i378.defaultUpdateType = i379[12]
  i378.defaultTimeScaleIndependent = !!i379[13]
  i378.defaultEaseType = i379[14]
  i378.defaultEaseOvershootOrAmplitude = i379[15]
  i378.defaultEasePeriod = i379[16]
  i378.defaultAutoKill = !!i379[17]
  i378.defaultLoopType = i379[18]
  i378.debugMode = !!i379[19]
  i378.debugStoreTargetId = !!i379[20]
  i378.showPreviewPanel = !!i379[21]
  i378.storeSettingsLocation = i379[22]
  i378.modules = request.d('DG.Tweening.Core.DOTweenSettings+ModulesSetup', i379[23], i378.modules)
  i378.createASMDEF = !!i379[24]
  i378.showPlayingTweens = !!i379[25]
  i378.showPausedTweens = !!i379[26]
  return i378
}

Deserializers["DG.Tweening.Core.DOTweenSettings+SafeModeOptions"] = function (request, data, root) {
  var i380 = root || request.c( 'DG.Tweening.Core.DOTweenSettings+SafeModeOptions' )
  var i381 = data
  i380.logBehaviour = i381[0]
  i380.nestedTweenFailureBehaviour = i381[1]
  return i380
}

Deserializers["DG.Tweening.Core.DOTweenSettings+ModulesSetup"] = function (request, data, root) {
  var i382 = root || request.c( 'DG.Tweening.Core.DOTweenSettings+ModulesSetup' )
  var i383 = data
  i382.showPanel = !!i383[0]
  i382.audioEnabled = !!i383[1]
  i382.physicsEnabled = !!i383[2]
  i382.physics2DEnabled = !!i383[3]
  i382.spriteEnabled = !!i383[4]
  i382.uiEnabled = !!i383[5]
  i382.textMeshProEnabled = !!i383[6]
  i382.tk2DEnabled = !!i383[7]
  i382.deAudioEnabled = !!i383[8]
  i382.deUnityExtendedEnabled = !!i383[9]
  i382.epoOutlineEnabled = !!i383[10]
  return i382
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i384 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i385 = data
  var i387 = i385[0]
  var i386 = []
  for(var i = 0; i < i387.length; i += 1) {
    i386.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i387[i + 0]) );
  }
  i384.files = i386
  i384.componentToPrefabIds = i385[1]
  return i384
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i390 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i391 = data
  i390.path = i391[0]
  request.r(i391[1], i391[2], 0, i390, 'unityObject')
  return i390
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i392 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i393 = data
  var i395 = i393[0]
  var i394 = []
  for(var i = 0; i < i395.length; i += 1) {
    i394.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i395[i + 0]) );
  }
  i392.scriptsExecutionOrder = i394
  var i397 = i393[1]
  var i396 = []
  for(var i = 0; i < i397.length; i += 1) {
    i396.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i397[i + 0]) );
  }
  i392.sortingLayers = i396
  var i399 = i393[2]
  var i398 = []
  for(var i = 0; i < i399.length; i += 1) {
    i398.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i399[i + 0]) );
  }
  i392.cullingLayers = i398
  i392.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i393[3], i392.timeSettings)
  i392.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i393[4], i392.physicsSettings)
  i392.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i393[5], i392.physics2DSettings)
  i392.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i393[6], i392.qualitySettings)
  i392.enableRealtimeShadows = !!i393[7]
  i392.enableAutoInstancing = !!i393[8]
  i392.enableStaticBatching = !!i393[9]
  i392.enableDynamicBatching = !!i393[10]
  i392.lightmapEncodingQuality = i393[11]
  i392.desiredColorSpace = i393[12]
  var i401 = i393[13]
  var i400 = []
  for(var i = 0; i < i401.length; i += 1) {
    i400.push( i401[i + 0] );
  }
  i392.allTags = i400
  return i392
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i404 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i405 = data
  i404.name = i405[0]
  i404.value = i405[1]
  return i404
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i408 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i409 = data
  i408.id = i409[0]
  i408.name = i409[1]
  i408.value = i409[2]
  return i408
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i412 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i413 = data
  i412.id = i413[0]
  i412.name = i413[1]
  return i412
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i414 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i415 = data
  i414.fixedDeltaTime = i415[0]
  i414.maximumDeltaTime = i415[1]
  i414.timeScale = i415[2]
  i414.maximumParticleTimestep = i415[3]
  return i414
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i416 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i417 = data
  i416.gravity = new pc.Vec3( i417[0], i417[1], i417[2] )
  i416.defaultSolverIterations = i417[3]
  i416.bounceThreshold = i417[4]
  i416.autoSyncTransforms = !!i417[5]
  i416.autoSimulation = !!i417[6]
  var i419 = i417[7]
  var i418 = []
  for(var i = 0; i < i419.length; i += 1) {
    i418.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i419[i + 0]) );
  }
  i416.collisionMatrix = i418
  return i416
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i422 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i423 = data
  i422.enabled = !!i423[0]
  i422.layerId = i423[1]
  i422.otherLayerId = i423[2]
  return i422
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i424 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i425 = data
  request.r(i425[0], i425[1], 0, i424, 'material')
  i424.gravity = new pc.Vec2( i425[2], i425[3] )
  i424.positionIterations = i425[4]
  i424.velocityIterations = i425[5]
  i424.velocityThreshold = i425[6]
  i424.maxLinearCorrection = i425[7]
  i424.maxAngularCorrection = i425[8]
  i424.maxTranslationSpeed = i425[9]
  i424.maxRotationSpeed = i425[10]
  i424.baumgarteScale = i425[11]
  i424.baumgarteTOIScale = i425[12]
  i424.timeToSleep = i425[13]
  i424.linearSleepTolerance = i425[14]
  i424.angularSleepTolerance = i425[15]
  i424.defaultContactOffset = i425[16]
  i424.autoSimulation = !!i425[17]
  i424.queriesHitTriggers = !!i425[18]
  i424.queriesStartInColliders = !!i425[19]
  i424.callbacksOnDisable = !!i425[20]
  i424.reuseCollisionCallbacks = !!i425[21]
  i424.autoSyncTransforms = !!i425[22]
  var i427 = i425[23]
  var i426 = []
  for(var i = 0; i < i427.length; i += 1) {
    i426.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i427[i + 0]) );
  }
  i424.collisionMatrix = i426
  return i424
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i430 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i431 = data
  i430.enabled = !!i431[0]
  i430.layerId = i431[1]
  i430.otherLayerId = i431[2]
  return i430
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i432 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i433 = data
  var i435 = i433[0]
  var i434 = []
  for(var i = 0; i < i435.length; i += 1) {
    i434.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i435[i + 0]) );
  }
  i432.qualityLevels = i434
  var i437 = i433[1]
  var i436 = []
  for(var i = 0; i < i437.length; i += 1) {
    i436.push( i437[i + 0] );
  }
  i432.names = i436
  i432.shadows = i433[2]
  i432.anisotropicFiltering = i433[3]
  i432.antiAliasing = i433[4]
  i432.lodBias = i433[5]
  i432.shadowCascades = i433[6]
  i432.shadowDistance = i433[7]
  i432.shadowmaskMode = i433[8]
  i432.shadowProjection = i433[9]
  i432.shadowResolution = i433[10]
  i432.softParticles = !!i433[11]
  i432.softVegetation = !!i433[12]
  i432.activeColorSpace = i433[13]
  i432.desiredColorSpace = i433[14]
  i432.masterTextureLimit = i433[15]
  i432.maxQueuedFrames = i433[16]
  i432.particleRaycastBudget = i433[17]
  i432.pixelLightCount = i433[18]
  i432.realtimeReflectionProbes = !!i433[19]
  i432.shadowCascade2Split = i433[20]
  i432.shadowCascade4Split = new pc.Vec3( i433[21], i433[22], i433[23] )
  i432.streamingMipmapsActive = !!i433[24]
  i432.vSyncCount = i433[25]
  i432.asyncUploadBufferSize = i433[26]
  i432.asyncUploadTimeSlice = i433[27]
  i432.billboardsFaceCameraPosition = !!i433[28]
  i432.shadowNearPlaneOffset = i433[29]
  i432.streamingMipmapsMemoryBudget = i433[30]
  i432.maximumLODLevel = i433[31]
  i432.streamingMipmapsAddAllCameras = !!i433[32]
  i432.streamingMipmapsMaxLevelReduction = i433[33]
  i432.streamingMipmapsRenderersPerFrame = i433[34]
  i432.resolutionScalingFixedDPIFactor = i433[35]
  i432.streamingMipmapsMaxFileIORequests = i433[36]
  i432.currentQualityLevel = i433[37]
  return i432
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Components.CanvasGroup":{"m_Alpha":0,"m_Interactable":1,"m_BlocksRaycasts":2,"m_IgnoreParentGroups":3,"enabled":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"referenceAmbientProbe":36,"useReferenceAmbientProbe":37,"customReflection":38,"defaultReflection":40,"defaultReflectionMode":42,"defaultReflectionResolution":43,"sunLightObjectId":44,"pixelLightCount":45,"defaultReflectionHDR":46,"hasLightDataAsset":47,"hasManualGenerate":48},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"lightmapEncodingQuality":11,"desiredColorSpace":12,"allTags":13},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37}}

Deserializers.requiredComponents = {"16":[17],"18":[17],"19":[17],"20":[17],"21":[17],"22":[17],"23":[24],"25":[0],"26":[27],"28":[27],"29":[27],"30":[27],"31":[27],"32":[27],"33":[27],"34":[35],"36":[35],"37":[35],"38":[35],"39":[35],"40":[35],"41":[35],"42":[35],"43":[35],"44":[35],"45":[35],"46":[35],"47":[35],"48":[0],"49":[50],"51":[52],"53":[52],"3":[2],"54":[55],"56":[57],"58":[55],"59":[2],"60":[2],"6":[3],"8":[7,2],"61":[2],"5":[3],"62":[2],"63":[2],"64":[2],"65":[2],"66":[2],"67":[2],"68":[2],"69":[2],"70":[2],"71":[7,2],"72":[2],"73":[2],"74":[2],"75":[2],"76":[7,2],"77":[2],"78":[12],"79":[12],"13":[12],"80":[12],"81":[0],"82":[0],"83":[84],"85":[0],"86":[2],"87":[50,2],"88":[2,7],"89":[2],"90":[7,2],"91":[50],"92":[7,2],"93":[2],"94":[55]}

Deserializers.types = ["UnityEngine.Camera","UnityEngine.AudioListener","UnityEngine.RectTransform","UnityEngine.Canvas","UnityEngine.EventSystems.UIBehaviour","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","UnityEngine.CanvasRenderer","UnityEngine.UI.Image","UnityEngine.CanvasGroup","UnityEngine.MonoBehaviour","TestUnityTask","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.Shader","DG.Tweening.Core.DOTweenSettings","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.SkinnedMeshRenderer","UnityEngine.FlareLayer","UnityEngine.ConstantForce","UnityEngine.Rigidbody","UnityEngine.Joint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.FixedJoint","UnityEngine.CharacterJoint","UnityEngine.ConfigurableJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.MeshRenderer","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","UnityEngine.U2D.Animation.SpriteSkin","UnityEngine.SpriteRenderer","Unity.VisualScripting.ScriptMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.ContentSizeFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.Mask","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RawImage","UnityEngine.UI.RectMask2D","UnityEngine.UI.Scrollbar","UnityEngine.UI.ScrollRect","UnityEngine.UI.Slider","UnityEngine.UI.Text","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster","UnityEngine.U2D.SpriteShapeController","UnityEngine.U2D.SpriteShapeRenderer","UnityEngine.U2D.PixelPerfectCamera","TMPro.TextContainer","TMPro.TextMeshPro","TMPro.TextMeshProUGUI","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","Unity.VisualScripting.StateMachine"]

Deserializers.unityVersion = "2022.3.62f2";

Deserializers.productName = "TestLuna";

Deserializers.lunaInitializationTime = "01/21/2026 14:30:24";

Deserializers.lunaDaysRunning = "0.0";

Deserializers.lunaVersion = "7.0.0";

Deserializers.lunaSHA = "3bcc3e343f23b4c67e768a811a8d088c7f7adbc5";

Deserializers.creativeName = "";

Deserializers.lunaAppID = "28339";

Deserializers.projectId = "ca6daad6b3dbb14498d6b6ed5b77500d";

Deserializers.packagesInfo = "com.unity.textmeshpro: 3.0.7\ncom.unity.ugui: 1.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "False";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "0";

Deserializers.runtimeAnalysisExcludedMethodsCount = "0";

Deserializers.runtimeAnalysisExcludedModules = "";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "False";

Deserializers.isReferenceAmbientProbeBaked = "False";

Deserializers.isLunaCompilerV2Used = "True";

Deserializers.companyName = "DefaultCompany";

Deserializers.buildPlatform = "StandaloneWindows64";

Deserializers.applicationIdentifier = "com.DefaultCompany.2DProject";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = true;

Deserializers.buildID = "52b6a8b4-c00a-4faa-b7a8-6e3201e2906a";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[],[]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

