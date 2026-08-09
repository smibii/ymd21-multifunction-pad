/* Copyright 2022 QMK / James Young (@noroadsleft)
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 2 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <http://www.gnu.org/licenses/>.
 */

#include QMK_KEYBOARD_H
#include "raw_hid.h"

enum custom_keycodes {
    M_0_0 = SAFE_RANGE, M_0_1, M_0_2, M_0_3,
    M_1_0, M_1_1, M_1_2, M_1_3,
    M_2_0, M_2_1, M_2_2, M_2_3,
    M_3_0, M_3_1, M_3_2, M_3_3,
    M_4_0, M_4_1, M_4_2, M_4_3,
    M_5_0, M_5_1, M_5_2, M_5_3
};

const uint16_t PROGMEM keymaps[][MATRIX_ROWS][MATRIX_COLS] = {

    [0] = LAYOUT_ortho_6x4(
        M_0_0,  M_0_1,  M_0_2,  M_0_3,
        M_1_0,  M_1_1,  M_1_2,  M_1_3,
        M_2_0,  M_2_1,  M_2_2,  M_2_3,
        M_3_0,  M_3_1,  M_3_2,  M_3_3,
        M_4_0,  M_4_1,  M_4_2,  M_4_3,
        M_5_0,  M_5_1,  M_5_2,  M_5_3
    ),

    [1] = LAYOUT_ortho_6x4(
        _______, _______, _______, _______,
        _______, _______, _______, _______,
        _______, _______, _______, _______,
        _______, _______, _______, _______,
        _______, _______, _______, _______,
        _______, _______, _______, _______
    ),
};

bool process_record_user(uint16_t keycode, keyrecord_t *record) {
    if (keycode >= M_0_0 && keycode <= M_5_3) {
        uint8_t data[32] = {0}; 
        
        data[0] = record->event.key.row;
        data[1] = record->event.key.col;
        data[2] = record->event.pressed ? 1 : 0;

        raw_hid_send(data, sizeof(data));

        return false;
    }
    return true;
}

void raw_hid_receive(uint8_t *data, uint8_t length) {
    if (data[0] == 'L') {
        uint8_t r         = data[1];
        uint8_t g         = data[2];
        uint8_t b         = data[3];
        uint8_t led_index = data[4];

        #if defined(RGBLIGHT_ENABLE)
            rgblight_setrgb_at(r, g, b, led_index);
        #elif defined(RGB_MATRIX_ENABLE)
            rgb_matrix_set_color(led_index, r, g, b);
        #endif
    }

    if (data[0] == 'F') {
        uint8_t r           = data[1];
        uint8_t g           = data[2];
        uint8_t b           = data[3];
        uint8_t start_index = data[4];
        uint8_t end_index   = data[5];

        for (uint8_t i = start_index; i <= end_index; i++) {
            #if defined(RGBLIGHT_ENABLE)
                rgblight_setrgb_at(r, g, b, i);
            #elif defined(RGB_MATRIX_ENABLE)
                rgb_matrix_set_color(i, r, g, b);
            #endif
        }
    }

    if (data[0] == 'S') {
        uint8_t r           = data[1];
        uint8_t g           = data[2];
        uint8_t b           = data[3];

        #if defined(RGBLIGHT_ENABLE)
            rgblight_setrgb(r, g, b);
        #elif defined(RGB_MATRIX_ENABLE)
            rgb_matrix_set_color_all(r, g, b);
        #endif
    }
}
