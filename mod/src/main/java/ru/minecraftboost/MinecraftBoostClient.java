package ru.minecraftboost;

import com.google.gson.JsonObject;
import com.google.gson.JsonParser;
import net.fabricmc.api.ClientModInitializer;
import net.fabricmc.fabric.api.client.event.lifecycle.v1.ClientTickEvents;
import net.fabricmc.loader.api.FabricLoader;
import net.minecraft.client.Minecraft;

import java.lang.reflect.Method;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.attribute.FileTime;
import java.util.HashMap;
import java.util.Map;

public final class MinecraftBoostClient implements ClientModInitializer {
    private static final Path SETTINGS_FILE = FabricLoader.getInstance()
            .getConfigDir().resolve("minecraftboost").resolve("settings.json");
    private static final Map<String, Object> ORIGINAL_VALUES = new HashMap<>();
    private static FileTime lastModified;
    private static int ticksSinceCheck;
    private static JsonObject settings = new JsonObject();
    private static boolean capturedOriginalValues;

    @Override
    public void onInitializeClient() {
        readSettings();
        ClientTickEvents.END_CLIENT_TICK.register(client -> {
            if (client.player == null || client.level == null) return;
            if (++ticksSinceCheck >= 40) {
                ticksSinceCheck = 0;
                readSettings();
            }
            if (!capturedOriginalValues) captureOriginalValues(client);
            applySettings(client);
        });
    }

    private static void readSettings() {
        try {
            if (!Files.exists(SETTINGS_FILE)) return;
            FileTime modified = Files.getLastModifiedTime(SETTINGS_FILE);
            if (modified.equals(lastModified)) return;
            settings = JsonParser.parseString(Files.readString(SETTINGS_FILE, StandardCharsets.UTF_8))
                    .getAsJsonObject();
            lastModified = modified;
        } catch (Exception exception) {
            System.err.println("[Minecraft Boost] Settings read failed: " + exception.getMessage());
        }
    }

    private static boolean enabled(String key) {
        try { return settings.has(key) && settings.get(key).getAsBoolean(); }
        catch (Exception ignored) { return false; }
    }

    private static void captureOriginalValues(Minecraft client) {
        Object options = client.options;
        for (String name : new String[]{"renderDistance", "simulationDistance",
                "entityDistanceScaling", "graphicsMode", "particles", "cloudStatus"}) {
            try {
                Object option = invoke(options, name);
                ORIGINAL_VALUES.put(name, invoke(option, "get"));
            } catch (Exception exception) {
                System.err.println("[Minecraft Boost] Option unavailable: " + name);
            }
        }
        capturedOriginalValues = true;
    }

    private static Object original(String name) { return ORIGINAL_VALUES.get(name); }

    private static void applySettings(Minecraft client) {
        Object options = client.options;
        setValue(options, "renderDistance", enabled("optimizeChunks") ? 8
                : enabled("boostFps") ? 10 : original("renderDistance"));
        setValue(options, "simulationDistance", enabled("optimizeMemory") ? 4
                : enabled("reduceLag") ? 5 : original("simulationDistance"));
        setEnum(options, "particles", enabled("reduceParticles") ? "MINIMAL" : enumName(original("particles")));
        setEnum(options, "graphicsMode", enabled("reduceGraphics") || enabled("boostFps")
                ? "FAST" : enumName(original("graphicsMode")));
        setEnum(options, "cloudStatus", enabled("reduceGraphics") ? "OFF" : enumName(original("cloudStatus")));
        setValue(options, "entityDistanceScaling", enabled("optimizeMemory")
                ? 0.5D : enabled("boostFps") ? 0.75D : original("entityDistanceScaling"));
    }

    private static String enumName(Object value) {
        return value instanceof Enum<?> enumValue ? enumValue.name() : null;
    }

    private static void setEnum(Object options, String optionName, String constant) {
        if (constant == null) return;
        try {
            Object option = invoke(options, optionName);
            Object current = invoke(option, "get");
            if (!(current instanceof Enum<?> enumValue)) return;
            @SuppressWarnings({"rawtypes", "unchecked"})
            Object value = Enum.valueOf((Class) enumValue.getDeclaringClass(), constant);
            invoke(option, "set", value);
        } catch (Exception exception) {
            System.err.println("[Minecraft Boost] Could not apply " + optionName + ": " + exception.getMessage());
        }
    }

    private static void setValue(Object options, String optionName, Object value) {
        if (value == null) return;
        try {
            Object option = invoke(options, optionName);
            invoke(option, "set", value);
        } catch (Exception exception) {
            System.err.println("[Minecraft Boost] Could not apply " + optionName + ": " + exception.getMessage());
        }
    }

    private static Object invoke(Object target, String name, Object... args) throws Exception {
        for (Method method : target.getClass().getMethods()) {
            if (!method.getName().equals(name) || method.getParameterCount() != args.length) continue;
            if (args.length == 0 || wrap(method.getParameterTypes()[0]).isAssignableFrom(args[0].getClass()))
                return method.invoke(target, args);
        }
        throw new NoSuchMethodException(name);
    }

    private static Class<?> wrap(Class<?> type) {
        if (!type.isPrimitive()) return type;
        if (type == int.class) return Integer.class;
        if (type == double.class) return Double.class;
        if (type == boolean.class) return Boolean.class;
        if (type == long.class) return Long.class;
        if (type == float.class) return Float.class;
        if (type == short.class) return Short.class;
        if (type == byte.class) return Byte.class;
        if (type == char.class) return Character.class;
        return type;
    }
}
