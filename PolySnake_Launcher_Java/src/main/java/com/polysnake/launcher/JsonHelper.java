package com.polysnake.launcher;

import java.util.LinkedHashMap;
import java.util.Map;

/**
 * Minimal zero-dependency JSON parser and serializer for flat PolySnake config/result objects.
 */
public final class JsonHelper {
    private JsonHelper() {
    }

    public static Map<String, String> parseFlatObject(String json) {
        Map<String, String> map = new LinkedHashMap<>();
        if (json == null) {
            return map;
        }

        int i = 0;
        int n = json.length();
        while (i < n) {
            int keyStart = json.indexOf('"', i);
            if (keyStart < 0) break;

            int keyEnd = findClosingQuote(json, keyStart + 1);
            if (keyEnd < 0) break;

            String key = unescape(json.substring(keyStart + 1, keyEnd));
            int colon = json.indexOf(':', keyEnd + 1);
            if (colon < 0) break;

            int valStart = skipWhitespace(json, colon + 1);
            if (valStart >= n) break;

            char c = json.charAt(valStart);
            if (c == '"') {
                int valEnd = findClosingQuote(json, valStart + 1);
                if (valEnd < 0) break;
                map.put(key, unescape(json.substring(valStart + 1, valEnd)));
                i = valEnd + 1;
            } else {
                int valEnd = valStart;
                while (valEnd < n) {
                    char vc = json.charAt(valEnd);
                    if (vc == ',' || vc == '}' || Character.isWhitespace(vc)) {
                        break;
                    }
                    valEnd++;
                }
                map.put(key, json.substring(valStart, valEnd).trim());
                i = valEnd;
            }
        }
        return map;
    }

    public static String quote(String value) {
        if (value == null) {
            return "null";
        }
        StringBuilder sb = new StringBuilder(value.length() + 2);
        sb.append('"');
        for (int i = 0; i < value.length(); i++) {
            char ch = value.charAt(i);
            switch (ch) {
                case '"' -> sb.append("\\\"");
                case '\\' -> sb.append("\\\\");
                case '\n' -> sb.append("\\n");
                case '\r' -> sb.append("\\r");
                case '\t' -> sb.append("\\t");
                default -> sb.append(ch);
            }
        }
        sb.append('"');
        return sb.toString();
    }

    private static int skipWhitespace(String s, int index) {
        while (index < s.length() && Character.isWhitespace(s.charAt(index))) {
            index++;
        }
        return index;
    }

    private static int findClosingQuote(String s, int start) {
        for (int i = start; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c == '\\') {
                i++;
            } else if (c == '"') {
                return i;
            }
        }
        return -1;
    }

    private static String unescape(String s) {
        StringBuilder sb = new StringBuilder(s.length());
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c == '\\' && i + 1 < s.length()) {
                char next = s.charAt(++i);
                switch (next) {
                    case 'n' -> sb.append('\n');
                    case 'r' -> sb.append('\r');
                    case 't' -> sb.append('\t');
                    case '"' -> sb.append('"');
                    case '\\' -> sb.append('\\');
                    default -> sb.append(next);
                }
            } else {
                sb.append(c);
            }
        }
        return sb.toString();
    }
}
